using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Caching;
using System.Web.Mvc;
using Portfolio.Models;
using Portfolio.Models.ViewModels;

namespace Portfolio.Controllers
{
    public class HomeController : Controller
    {
        private readonly PortfolioDbContext db = new PortfolioDbContext();

        public ActionResult Index()
        {
            var vm = new PortfolioViewModel
            {
                Profile = db.ProfileSettings.FirstOrDefault() ?? new ProfileSettings(),
                Projects = db.Projects.OrderBy(p => p.DisplayOrder).ThenByDescending(p => p.CreatedAt).ToList(),
                Skills = db.Skills.Where(s => s.IsVisible).OrderBy(s => s.DisplayOrder).ToList(),
                Experiences = db.Experiences.OrderBy(e => e.DisplayOrder).ToList()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult Contact(ContactMessage model)
        {
            // ── Rate limit: 1 message per IP per 60 seconds ──────────────────
            var ip = Request.UserHostAddress ?? "unknown";
            var cacheKey = "contact_rl_" + ip;
            if (HttpRuntime.Cache[cacheKey] != null)
                return Json(new { ok = false, errors = new[] { "Please wait a moment before sending another message." } });

            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(model.SenderName))
                errors.Add("Name is required.");
            if (string.IsNullOrWhiteSpace(model.SenderEmail) || !model.SenderEmail.Contains("@"))
                errors.Add("A valid email is required.");
            if (string.IsNullOrWhiteSpace(model.Message) || model.Message.Trim().Length < 10)
                errors.Add("Message must be at least 10 characters.");

            if (errors.Count > 0)
                return Json(new { ok = false, errors });

            var msg = new ContactMessage
            {
                SenderName = model.SenderName.Trim(),
                SenderEmail = model.SenderEmail.Trim(),
                Subject = string.IsNullOrWhiteSpace(model.Subject) ? "Portfolio enquiry" : model.Subject.Trim(),
                Message = model.Message.Trim(),
                IsRead = false,
                CreatedAt = DateTime.Now
            };

            db.ContactMessages.Add(msg);
            db.SaveChanges();

            // Lock this IP for 60 seconds after a successful send
            HttpRuntime.Cache.Insert(cacheKey, 1, null,
                DateTime.Now.AddSeconds(60), Cache.NoSlidingExpiration,
                CacheItemPriority.Normal, null);

            return Json(new { ok = true, message = "Message received — I'll get back to you shortly." });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}