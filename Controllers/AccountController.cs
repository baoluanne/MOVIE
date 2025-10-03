using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MOVIE.Models;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;


namespace MOVIE.Controllers
{
    public class AccountController : Controller
    {
        MOVIEContext db = new();
        private readonly ILogger<AccountController> _logger;
        public AccountController(ILogger<AccountController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login()
        {
            string Username = HttpContext.Session.GetString("Username");
            if (String.IsNullOrEmpty(Username))
            {
                return View();
            }
            else
            {
                return RedirectToAction("index", "Home");
            }
        }
        [HttpPost]
        public IActionResult Login(string user, string pass)
        {
            if (HttpContext.Session.GetString("Username") != null)
            {
                return RedirectToAction("index", "Home");
            }

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                ViewBag.Error = "Username and Password can't be blank!";
                return View();
            }

            string HashPass = Calculator.SHA256Hash(pass);
            var User = db.Accounts.SingleOrDefault(m => m.Username == user && (m.Password == HashPass || m.Password == pass));

            if (User == null)
            {
                /*                LoginState.WrongPassNum++;
                */
                ViewBag.Error = "Incorrect Username or Password!";
                return View();
            }
            HttpContext.Session.SetString("Username", User.Username);
            HttpContext.Session.SetString("Role", User.Role);
            LoginState.UserAcc(User.Username);

            if (User.Role.Equals("Admin"))
            {

                return RedirectToAction("Index", "Admin");
            }
            else
            {

                return RedirectToAction("index", "Home");
            }
        }
        [HttpGet]
        public IActionResult Register()
        {
            if (HttpContext.Session.GetString("UserName") == null)
            {
                /*                LoginState.ResetLoginState();
                */
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public IActionResult Register(string user, string pass, string repass, string name, string mail, string phone, string address)
        {
            if (HttpContext.Session.GetString("user") != null)
            {
                return RedirectToAction("index", "Home");
            }

            if (string.IsNullOrEmpty(name))
            {
                ViewBag.Error = "Account name cannot be empty!";
            }
            else if (string.IsNullOrEmpty(user))
            {
                ViewBag.Error = "Username cannot be empty!";
            }
            else if (string.IsNullOrEmpty(pass))
            {
                ViewBag.Error = "Password cannot be empty!";
            }
            else if (phone.Length != 10 || !int.TryParse(phone, out _) || !phone.StartsWith("0"))
            {
                ViewBag.Error = "Phone number must be a 10-digit integer starting with 0.";
            }
            else if (string.IsNullOrEmpty(mail))
            {
                ViewBag.Error = "Email cannot be empty!!";
            }
            else if (string.IsNullOrEmpty(address))
            {
                ViewBag.Error = "Address cannot be empty!!";
            }
            else
            {
                var Users = db.Accounts.SingleOrDefault(m => m.Username == user);
                if (pass.Length < 6)
                {
                    ViewBag.Error = "Password atleast 6 character!";
                }
                else if (!pass.Equals(repass))
                {
                    ViewBag.Error = "Re-entered password is wrong!";
                }
                else if (Users != null)
                {
                    ViewBag.Error = "This account already exists!";
                }
                else
                {
                    string HashPass = Calculator.SHA256Hash(pass);
                    Account NewAcc = new() { Username = user, Password = HashPass, AccountName = name, Role = "user", Email = mail, Avartar = "/assets/images/avatar.jpg", Address = address, Phone = phone };
                    HttpContext.Session.SetString("UserName", user);
                    HttpContext.Session.SetString("Role", "user");
                    /*                    LoginState.SetLoginState(NewAcc);
                    */
                    db.Accounts.Add(NewAcc);
                    db.SaveChanges();
                    return RedirectToAction("Index", "Home");
                }
            }
            return View();
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            /*            LoginState.ResetLoginState();
            */
            return RedirectToAction("index", "Home");
        }
        public IActionResult Profile(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                id = HttpContext.Session.GetString("Username");
            }
            var ac = db.Accounts.SingleOrDefault(a => a.Username == id);
            if (ac != null)
            {
                return View(ac);

            }
            return RedirectToAction("index", "home");

        }
        /**//*[HttpPost]*/
        /*        public async Task<IActionResult> editProfile(string id, string name, string pass, string repass, string email, string address, string phone, IFormFile avatar)
                {
                    var acc = db.Accounts.SingleOrDefault(s => s.Username == id);
                    if (HttpContext.Session.GetString("id") != null)
                    {
                        return RedirectToAction("index", "Home");
                    }
                    if (string.IsNullOrEmpty(name))
                    {
                        ViewBag.Error = "Account Name can not be empty";
                    }
                    if (string.IsNullOrEmpty(email))
                    {
                        ViewBag.Error = "Email can not be empty";
                    }
                    if (string.IsNullOrEmpty(address))
                    {
                        ViewBag.Error = "Email can not be empty";
                    }
                    else if (string.IsNullOrEmpty(pass))
                    {
                        ViewBag.Error = "Password cannot be empty!";
                    }
                    else if (phone.Length != 10 || !int.TryParse(phone, out _) || !phone.StartsWith("0"))
                    {
                        ViewBag.Error = "Phone number must be a 10-digit integer starting with 0.";
                    }



                    if (pass.Length < 6)
                    {
                        ViewBag.Error = "Password atleast 6 character!";
                    }
                    else if (!pass.Equals(repass))
                    {
                        ViewBag.Error = "Re-entered password is wrong!";
                    }
                    else if (acc != null)
                    {
                        ViewBag.Error = "This account already exists!";
                    }
                    else
                    {
                        string HashPass = Calculator.SHA256Hash(pass);
                        acc.Password = HashPass;
                        acc.AccountName = name;
                        acc.Email = email;
                        acc.Address = address;
                        acc.Phone = phone;
                        if (avatar != null && avatar.Length > 0)
                        {
                            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
                            var extension = Path.GetExtension(avatar.FileName).ToLower();

                            if (allowedExtensions.Contains(extension))
                            {
                                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", "avatar");
                                if (!Directory.Exists(uploadPath))
                                {
                                    Directory.CreateDirectory(uploadPath);
                                }
                                var existingFiles = Directory.GetFiles(uploadPath, $"{LoginState.UserAcc.Username}.*");
                                foreach (var filePath in existingFiles)
                                {
                                    System.IO.File.Delete(filePath);
                                }
                                var newFileName = $"{LoginState.UserAcc.Username}{extension}";
                                var fullPath = Path.Combine(uploadPath, newFileName);
                                using (var fileStream = new FileStream(fullPath, FileMode.Create))
                                {
                                    await avatar.CopyToAsync(fileStream);
                                }
                                acc.Avartar = Path.Combine("/img/avatar/", newFileName);
                            }
                            else
                            {
                                acc.Avartar = "/img/avatar/avatar.png";
                            }
                        }
                        else
                        {
                            acc.Avartar = "/img/avatar/avatar.png";
                        }
                        db.SaveChanges();
                    }
                    return RedirectToAction("Profile", "Account");
                }
        */
    }
}