using ArtGalleryManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using System;
using System.IO;
using System.Security.Claims; // 🔹 For Claim
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http; // 🔹 For IFormFile
using Microsoft.AspNetCore.Identity; // 🔹 For _userManager
using Microsoft.AspNetCore.Mvc;


namespace ArtGalleryManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        // ========== GET: Login ==========
        public IActionResult Login() => View();

        // ========== POST: Login ==========
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError("", "User not found.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                var isAdmin = await _userManager.IsInRoleAsync(user, "ADMIN");

                // ✅ Add custom claims
              var claims = new List<Claim>
              {
                  new Claim("FullName", user.FullName ?? ""),
                  new Claim("ProfileImageUrl", user.ProfileImageUrl ?? "/images/user-default.png"),
                  new Claim(ClaimTypes.Role, isAdmin ? "Admin" : "User")
              };

                var claimsIdentity = new ClaimsIdentity(claims, IdentityConstants.ApplicationScheme);

                await _signInManager.SignInWithClaimsAsync(user, isPersistent: false, claims);

                return RedirectToAction("Index", isAdmin ? "Admin" : "Home");
            }


            if (result.IsLockedOut)
                ModelState.AddModelError("", "Account is locked out.");
            else if (result.IsNotAllowed)
                ModelState.AddModelError("", "Login is not allowed.");
            else
                ModelState.AddModelError("", "Invalid login attempt.");

            return View(model);
        }

        // ========== GET: Register ==========
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            string role = (model.Role ?? "USER").ToUpperInvariant();

            // ✅ Clear admin field if not selected
            if (role != "ADMIN")
            {
                model.AdminSecretCode = null;
                if (ModelState.ContainsKey(nameof(model.AdminSecretCode)))
                {
                    ModelState.Remove(nameof(model.AdminSecretCode));
                }
            }

            if (!ModelState.IsValid)
                return View(model);

            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError("", "An account with this email already exists.");
                return View(model);
            }
            //secrate addmin 
            const string ADMIN_SECRET_CODE = "ADMIN@2025";
            if (role == "ADMIN")
            {
                if (string.IsNullOrWhiteSpace(model.AdminSecretCode) || model.AdminSecretCode != ADMIN_SECRET_CODE)
                {
                    ModelState.AddModelError(nameof(model.AdminSecretCode), "Invalid admin code.");
                    return View(model);
                }
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                Role = role,
                EmailConfirmed = true,
                ProfileImageUrl = role == "ADMIN"
                ? "/images/admin-default.png" // ✅ Admin ke liye alag image
                : "/images/user-default.png"  // ✅ User ke liye default image
            };


            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                    await _roleManager.CreateAsync(new IdentityRole(role));

                await _userManager.AddToRoleAsync(user, role);
                await _signInManager.SignInAsync(user, isPersistent: false);

                return RedirectToAction("Index", role == "ADMIN" ? "Admin" : "Home");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }




        // ========== POST: Logout ==========
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(user); // 👈 isko view bhej rahe hain
        }


        // GET
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var model = new EditProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                ProfileImageUrl = user.ProfileImageUrl
                // Add other editable fields
            };

            return View(model);
        }

        // POST
        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> EditProfile(EditProfileViewModel model, IFormFile newProfileImage)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            user.FullName = model.FullName;
            user.Email = model.Email;

            if (newProfileImage != null && newProfileImage.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/profiles");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(newProfileImage.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await newProfileImage.CopyToAsync(stream);
                }

                user.ProfileImageUrl = "/images/profiles/" + fileName;
            }

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                // Update Claims if necessary (so navbar gets new image)
                await _signInManager.RefreshSignInAsync(user);
                return RedirectToAction("Profile");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> SaveProfile(ProfileViewModel model, IFormFile profileImage)
        {
            var user = await _userManager.GetUserAsync(User);

            if (profileImage != null && profileImage.Length > 0)
            {
                var fileExt = Path.GetExtension(profileImage.FileName);
                var fileName = $"{Guid.NewGuid()}{fileExt}";
                var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/profiles", fileName);

                using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    await profileImage.CopyToAsync(stream);
                }

                user.ProfileImageUrl = "/images/profiles/" + fileName;

                // Update claim too
                var existingClaim = (await _userManager.GetClaimsAsync(user)).FirstOrDefault(c => c.Type == "ProfileImageUrl");
                if (existingClaim != null)
                    await _userManager.RemoveClaimAsync(user, existingClaim);
                await _userManager.AddClaimAsync(user, new Claim("ProfileImageUrl", user.ProfileImageUrl));

                await _userManager.UpdateAsync(user);

                // Re-login user so that new claim applies
                await _signInManager.RefreshSignInAsync(user);
            }

            // Redirect to profile or wherever
            return RedirectToAction("Profile");
        }



    }
}
