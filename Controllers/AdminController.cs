using System;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Portfolio.Helpers;
using Portfolio.Models;
using Portfolio.Models.ViewModels;

namespace Portfolio.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly PortfolioDbContext db = new PortfolioDbContext();

        // ------------------------------------------------------------- AUTH ----
        [AllowAnonymous]
        [HttpGet]
        public ActionResult Login()
        {
            if (User.Identity.IsAuthenticated) return RedirectToAction("Dashboard");
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string username, string password, string returnUrl)
        {
            var user = db.AdminUsers.FirstOrDefault(u => u.Username == username);

            if (user == null || !PasswordHasher.Verify(password, user.PasswordHash))
            {
                ViewBag.Error = "Invalid credentials.";
                return View();
            }

            // Automatic seamless migration: if the user was still on SHA-256, upgrade to BCrypt now!
            if (!PasswordHasher.IsBCrypt(user.PasswordHash))
            {
                user.PasswordHash = PasswordHasher.Hash(password);
            }

            user.LastLogin = DateTime.Now;
            db.SaveChanges();

            FormsAuthentication.SetAuthCookie(user.Username, false);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }

        // -------------------------------------------------------- DASHBOARD ----
        public ActionResult Dashboard()
        {
            var vm = new DashboardViewModel
            {
                TotalProjects = db.Projects.Count(),
                UnreadMessages = db.ContactMessages.Count(m => !m.IsRead),
                ActiveSkills = db.Skills.Count(s => s.IsVisible),
                AvailabilityStatus = db.ProfileSettings.Select(p => p.AvailabilityStatus).FirstOrDefault(),
                RecentMessages = db.ContactMessages.OrderByDescending(m => m.CreatedAt).Take(5).ToList()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult ToggleAvailability(bool value)
        {
            var p = db.ProfileSettings.FirstOrDefault();
            if (p == null) return Json(new { ok = false });

            p.AvailabilityStatus = value;
            p.UpdatedAt = DateTime.Now;
            db.SaveChanges();
            return Json(new { ok = true, value = p.AvailabilityStatus });
        }

        // ---------------------------------------------------------- PROFILE ----
        public new ActionResult Profile()
        {
            var p = db.ProfileSettings.FirstOrDefault() ?? new ProfileSettings();
            return View(p);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public new ActionResult Profile(ProfileSettings form)
        {
            var p = db.ProfileSettings.FirstOrDefault();
            if (p == null)
            {
                p = new ProfileSettings();
                db.ProfileSettings.Add(p);
            }

            p.FullName = form.FullName;
            p.Headline = form.Headline;
            p.Bio = form.Bio;
            p.Location = form.Location;
            p.AvailabilityStatus = form.AvailabilityStatus;
            p.StatusText = form.StatusText;
            p.Email = form.Email;
            p.GithubUrl = form.GithubUrl;
            p.LinkedinUrl = form.LinkedinUrl;
            p.UpdatedAt = DateTime.Now;

            db.SaveChanges();
            TempData["Toast"] = "Profile saved.";
            return RedirectToAction("Profile");
        }

        // --------------------------------------------------------- PROJECTS ----
        public ActionResult Projects()
        {
            var list = db.Projects.OrderBy(p => p.DisplayOrder).ThenByDescending(p => p.CreatedAt).ToList();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult SaveProject(Project form)
        {
            if (string.IsNullOrWhiteSpace(form.Title))
                return Json(new { ok = false, errors = new[] { "Title is required." } });

            Project entity;
            if (form.Id > 0)
            {
                entity = db.Projects.Find(form.Id);
                if (entity == null) return Json(new { ok = false, errors = new[] { "Project not found." } });
            }
            else
            {
                entity = new Project { CreatedAt = DateTime.Now };
                db.Projects.Add(entity);
            }

            entity.Title = form.Title.Trim();

            // Build slug and ensure it is unique across all other projects
            var baseSlug = string.IsNullOrWhiteSpace(form.Slug)
                ? Slugify(form.Title)
                : Slugify(form.Slug);
            var slug = baseSlug;
            var counter = 2;
            while (db.Projects.Any(p => p.Slug == slug && p.Id != entity.Id))
                slug = baseSlug + "-" + counter++;
            entity.Slug = slug;
            entity.ShortDescription = form.ShortDescription;
            entity.TechStack = form.TechStack;
            entity.LiveDemoUrl = form.LiveDemoUrl;
            entity.GithubUrl = form.GithubUrl;
            entity.ThumbnailUrl = form.ThumbnailUrl;
            entity.IsFeatured = form.IsFeatured;
            entity.DisplayOrder = form.DisplayOrder;

            db.SaveChanges();
            return Json(new { ok = true, id = entity.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult DeleteProject(int id)
        {
            var p = db.Projects.Find(id);
            if (p == null) return Json(new { ok = false });
            db.Projects.Remove(p);
            db.SaveChanges();
            return Json(new { ok = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult ToggleProjectFeatured(int id, bool value)
        {
            var p = db.Projects.Find(id);
            if (p == null) return Json(new { ok = false });
            p.IsFeatured = value;
            db.SaveChanges();
            return Json(new { ok = true, value = p.IsFeatured });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult UpdateProjectOrder(int id, int order)
        {
            var p = db.Projects.Find(id);
            if (p == null) return Json(new { ok = false });
            p.DisplayOrder = order;
            db.SaveChanges();
            return Json(new { ok = true });
        }

        // ---------------------------------------------------- SKILLS + TIMELINE -
        public ActionResult Skills()
        {
            ViewBag.Experiences = db.Experiences.OrderBy(e => e.DisplayOrder).ToList();
            var skills = db.Skills.OrderBy(s => s.Category).ThenBy(s => s.DisplayOrder).ToList();
            return View(skills);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult SaveSkill(Skill form)
        {
            if (string.IsNullOrWhiteSpace(form.Name))
                return Json(new { ok = false, errors = new[] { "Skill name is required." } });

            Skill entity;
            if (form.Id > 0)
            {
                entity = db.Skills.Find(form.Id);
                if (entity == null) return Json(new { ok = false });
            }
            else
            {
                entity = new Skill();
                db.Skills.Add(entity);
            }

            entity.Name = form.Name.Trim();
            entity.Category = string.IsNullOrWhiteSpace(form.Category) ? "Backend" : form.Category.Trim();
            entity.DisplayOrder = form.DisplayOrder;
            entity.IsVisible = form.IsVisible;

            db.SaveChanges();
            return Json(new { ok = true, id = entity.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult DeleteSkill(int id)
        {
            var s = db.Skills.Find(id);
            if (s == null) return Json(new { ok = false });
            db.Skills.Remove(s);
            db.SaveChanges();
            return Json(new { ok = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult ToggleSkill(int id, bool value)
        {
            var s = db.Skills.Find(id);
            if (s == null) return Json(new { ok = false });
            s.IsVisible = value;
            db.SaveChanges();
            return Json(new { ok = true, value = s.IsVisible });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult SaveExperience(Experience form)
        {
            if (string.IsNullOrWhiteSpace(form.RoleOrDegree))
                return Json(new { ok = false, errors = new[] { "Role / degree is required." } });

            Experience entity;
            if (form.Id > 0)
            {
                entity = db.Experiences.Find(form.Id);
                if (entity == null) return Json(new { ok = false });
            }
            else
            {
                entity = new Experience();
                db.Experiences.Add(entity);
            }

            entity.Period = form.Period;
            entity.RoleOrDegree = form.RoleOrDegree.Trim();
            entity.Organization = form.Organization;
            entity.Description = form.Description;
            entity.DisplayOrder = form.DisplayOrder;

            db.SaveChanges();
            return Json(new { ok = true, id = entity.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult DeleteExperience(int id)
        {
            var e = db.Experiences.Find(id);
            if (e == null) return Json(new { ok = false });
            db.Experiences.Remove(e);
            db.SaveChanges();
            return Json(new { ok = true });
        }

        // ------------------------------------------------------------ INBOX ----
        public ActionResult Inbox()
        {
            var msgs = db.ContactMessages.OrderByDescending(m => m.CreatedAt).ToList();
            return View(msgs);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult ToggleMessageRead(int id, bool value)
        {
            var m = db.ContactMessages.Find(id);
            if (m == null) return Json(new { ok = false });
            m.IsRead = value;
            db.SaveChanges();
            return Json(new { ok = true, value = m.IsRead });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult DeleteMessage(int id)
        {
            var m = db.ContactMessages.Find(id);
            if (m == null) return Json(new { ok = false });
            db.ContactMessages.Remove(m);
            db.SaveChanges();
            return Json(new { ok = true });
        }

        // ----------------------------------------------------------- HELPERS ----
        private static string Slugify(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "project";
            var cleaned = new string(input.ToLowerInvariant()
                .Select(c => char.IsLetterOrDigit(c) ? c : '-').ToArray());
            while (cleaned.Contains("--")) cleaned = cleaned.Replace("--", "-");
            return cleaned.Trim('-');
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}