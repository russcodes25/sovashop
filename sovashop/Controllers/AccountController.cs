using sovashop.Models;
using sovashop.Services;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Web.Security;

namespace sovashop.Controllers
{
    public class AccountController : Controller
    {
        private UserService _userService = new UserService();

        // GET: Account/Login
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            if (ModelState.IsValid)
            {
                if (_userService.ValidateUser(model.Email, model.Password))
                {
                    FormsAuthentication.SetAuthCookie(model.Email, model.RememberMe);

                    // Update last login
                    var user = _userService.GetUserByEmail(model.Email);
                    user.LastLogin = DateTime.Now;

                    TempData["SuccessMessage"] = $"Welcome back, {user.FullName}!";

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "Invalid email or password.");
                }
            }
            return View(model);
        }

        // GET: Account/Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (_userService.CreateUser(model))
                {
                    FormsAuthentication.SetAuthCookie(model.Email, false);
                    TempData["SuccessMessage"] = "Registration successful! Welcome to SovaShop.";
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "Email already exists. Please use a different email.");
                }
            }
            return View(model);
        }

        // POST: Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Abandon();
            TempData["SuccessMessage"] = "You have been logged out successfully.";
            return RedirectToAction("Index", "Home");
        }

        // GET: Account/Profile
        [Authorize]
        public ActionResult Profile()
        {
            var user = _userService.GetUserByEmail(User.Identity.Name);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User profile not found.";
                return RedirectToAction("Index", "Home");
            }

            var model = new UserProfile
            {
                Email = user.Email,
                FullName = user.FullName,
                Phone = user.Phone,
                Address = user.Address,
                City = user.City,
                PostalCode = user.PostalCode,
                DateCreated = user.DateCreated,
                LastLogin = user.LastLogin
            };

            return View(model);
        }

        // POST: Account/Profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult Profile(UserProfile model)
        {
            if (ModelState.IsValid)
            {
                var user = _userService.GetUserByEmail(User.Identity.Name);
                if (user != null)
                {
                    user.FullName = model.FullName;
                    user.Phone = model.Phone;
                    user.Address = model.Address;
                    user.City = model.City;
                    user.PostalCode = model.PostalCode;

                    if (_userService.UpdateUser(user))
                    {
                        TempData["SuccessMessage"] = "Profile updated successfully!";
                        return RedirectToAction("Profile");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error updating profile. Please try again.");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "User not found.");
                }
            }
            return View(model);
        }

        // GET: Account/OrderHistory
        [Authorize]
        public ActionResult OrderHistory()
        {
            // This would typically fetch orders from database
            // For demo, returning empty list
            return View(new List<OrderConfirmationViewModel>());
        }
    }
}