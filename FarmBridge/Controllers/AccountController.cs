using System.Linq;
using System.Web.Mvc;
using FarmBridge.Models;

namespace FarmBridge.Controllers
{
    public class AccountController : Controller
    {
        private FarmBridgeContext db = new FarmBridgeContext();

        
        public ActionResult Login()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string loginId, string password, string role)
        {
            string cleanInput = (loginId ?? "").Trim().ToLower();
            string cleanPass = (password ?? "").Trim();

            
            if ((role == "Farmer" && (cleanInput == "farmer" || cleanInput == "farmer@farmbridge.com") && cleanPass == "123") ||
                (role == "Buyer" && (cleanInput == "buyer" || cleanInput == "buyer@farmbridge.com") && cleanPass == "123"))
            {
                Session["UserName"] = cleanInput;
                Session["UserRole"] = role;
                TempData["SuccessMsg"] = $"Welcome, {cleanInput}! You are logged in as a {role}.";
                return RedirectToAction("Index", "Crops");
            }

            
            var user = db.UserAccounts.FirstOrDefault(u =>
                (u.Username.ToLower() == cleanInput || u.Email.ToLower() == cleanInput) &&
                u.Password == cleanPass &&
                u.Role == role);

            if (user != null)
            {
                Session["UserName"] = user.FullName;
                Session["UserRole"] = user.Role;
                TempData["SuccessMsg"] = $"Welcome back, {user.FullName}! Logged in as {user.Role}.";
                return RedirectToAction("Index", "Crops");
            }

            TempData["ErrorMsg"] = "Invalid Username/Email, Password, or Role! Check your selected Role and try again.";
            return View();
        }

       
        public ActionResult Register()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(UserAccount model)
        {
            if (ModelState.IsValid)
            {
                model.Username = model.Username.Trim();
                model.Email = model.Email.Trim();
                model.Password = model.Password.Trim();

                bool exists = db.UserAccounts.Any(u =>
                    u.Username.ToLower() == model.Username.ToLower() ||
                    u.Email.ToLower() == model.Email.ToLower());

                if (exists)
                {
                    TempData["ErrorMsg"] = "This Username or Email is already registered!";
                    return View(model);
                }

                db.UserAccounts.Add(model);
                db.SaveChanges();

                Session["UserName"] = model.FullName;
                Session["UserRole"] = model.Role;
                TempData["SuccessMsg"] = $"Registration Successful! Welcome, {model.FullName} ({model.Role}).";
                return RedirectToAction("Index", "Crops");
            }

            return View(model);
        }

        
        public ActionResult ForgotPassword()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ForgotPassword(string loginId, string phone, string newPassword)
        {
            string cleanInput = (loginId ?? "").Trim().ToLower();
            string cleanPhone = (phone ?? "").Trim();

            var user = db.UserAccounts.FirstOrDefault(u =>
                (u.Username.ToLower() == cleanInput || u.Email.ToLower() == cleanInput) &&
                u.Phone == cleanPhone);

            if (user == null)
            {
                TempData["ErrorMsg"] = "No account matched that Username/Email and Mobile Number!";
                return View();
            }

            user.Password = (newPassword ?? "").Trim();
            db.SaveChanges();

            TempData["SuccessMsg"] = $"Password reset successful for {user.FullName}! Please log in with your new password.";
            return RedirectToAction("Login");
        }

        
        public ActionResult Logout()
        {
            Session.Clear();
            TempData["SuccessMsg"] = "You have been logged out successfully.";
            return RedirectToAction("Index", "Crops");
        }
    }
}