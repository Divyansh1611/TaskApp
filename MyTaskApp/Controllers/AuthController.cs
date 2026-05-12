using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyTaskApp.Data;
using MyTaskApp.Helpers;
using MyTaskApp.Models;
using MyTaskApp.Models.ViewModel;

namespace MyTaskApp.Controllers
{
    public class AuthController : Controller
    {
        // DI - AppDbContext inject ho raha hai
        //PRogram.cs mein register kiya tha 
        // Framework khud dega - hum nahi banayenge

        private readonly AppDbContext _db;

        public AuthController(AppDbContext db)
        {
            _db = db;
        }

        //Register 
        [HttpGet]

        public IActionResult Register()
        {
            // Agar already logged in hai 
            // toh Register page pe kyun aaya ?
            // Task page pe bhejo

            if (SessionHelper.IsLoggedIn(HttpContext.Session)){
                return RedirectToAction("Index", "Tasks");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            //Step1 - Form validation 
            // Require, Email formT, MinLength, Compare
            //sab ViewModel mein likja tha - Automatically check hota hai

            if (!ModelState.IsValid)
            {
                return View(model); // Errors ke saath form wapas do
            }

            // Step2 Email already exist ?
            bool emailExists = await _db.Users.AnyAsync(u => u.Email == model.Email);
            if (emailExists)
            {
                ModelState.AddModelError("Email", "Yeh email already registered hai!");
                return View(model);
            }

            var user = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                CreatedAt = DateTime.UtcNow
            };

            //Step 4 

            try
            {
                _db.Users.Add(user);
                int row_Affected = await _db.SaveChangesAsync();

                if (row_Affected > 0)
                {
                    TempData["Success"] = "Account Created! Try Login";
                    return RedirectToAction("Login");
                }
                else
                {
                    ModelState.AddModelError("", "Save nahi hua — dobara try karo!");
                    return View(model);
                }
            }
            catch (DbUpdateException ex)
            {
                ModelState.AddModelError("", "Database error aaya - doobara try karo !");
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "kuch galat ho gaya - doobara try karo!");
                return View(model);
            }
        }


        // Login
        [HttpGet]
        public IActionResult Login()
        {
            if (SessionHelper.IsLoggedIn(HttpContext.Session))
                return RedirectToAction("Index", "Tasks");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {

            //Step1 validation
            if (!ModelState.IsValid) {
                return View(model);
            }

            try
            {

                //Step2 
                var user = await _db.Users.FirstOrDefaultAsync(
                    u => u.Email == model.Email);

                // Step3 verify password

                if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
                {

                    ModelState.AddModelError("", "Email ya Password is wrong!");
                    return View(model);
                }

                //step 4
                // Session Creation - SQL Server Stores it 
                // Browser ko sirf SessionID milegi cokkie mein

                SessionHelper.SetUserId(HttpContext.Session, user.Id);
                SessionHelper.SetUserName(HttpContext.Session, user.FullName);
                SessionHelper.SetUserEmail(HttpContext.Session, user.Email);


                /*
                SessionHelper.SetUserId(HttpContext.Session, user.Id)
                        ↓
                session.SetInt32("UserId", 1)
                        ↓
                ISession (ASP.NET Core ka built-in)
                        ↓
                AddDistributedSqlServerCache  ← Program.cs mein configure kiya tha!
                        ↓
                SQL Server → dbo.Sessions table
                 * */



                return RedirectToAction("Index", "Tasks");

            }

            catch (Exception ex)
            {
                // DB se connect nahi hua, etc.
                ModelState.AddModelError("", "Kuch galat ho gaya — dobara try karo!");
                return View(model);
            }

        }

        //Logout
        public IActionResult Logout()
        {
            // SQL Server ke Sessions table se bhi delete hoga
            SessionHelper.ClearSession(HttpContext.Session);

            TempData["Success"] = "Logout ho gaye!";
            return RedirectToAction("Login");
        }

    }

}
