using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using MOVIE.Models;
using System;
using System.Linq;

namespace MOVIE.Controllers
{
    public class AdminController : Controller
    {

        MOVIEContext db = new();

        private readonly ILogger<AdminController> _logger;

        public AdminController(ILogger<AdminController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }


        public IActionResult Account()
        {
            return View(db.Accounts.ToList());
        }
        public IActionResult CreateAccount(string username, string pass, string name, string address, DateTime birthday, string phone, string email, string role)
        {
            if (string.IsNullOrEmpty(name))
            {
                ViewBag.Error = "Account name cannot be empty!";
            }
            else if (string.IsNullOrEmpty(username))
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
            else if (string.IsNullOrEmpty(email))
            {
                ViewBag.Error = "Email cannot be empty!!";
            }
            else if (string.IsNullOrEmpty(address))
            {
                ViewBag.Error = "Address cannot be empty!!";
            }
            else
            {
                var Users = db.Accounts.SingleOrDefault(m => m.Username == username);
                if (pass.Length < 6)
                {
                    ViewBag.Error = "Password atleast 6 character!";
                }

                else if (Users != null)
                {
                    ViewBag.Error = "This account already exists!";
                }
                else
                {
                    string HashPass = Calculator.SHA256Hash(pass);
                    Account NewAcc = new() { Username = username, Password = HashPass, AccountName = name, Role = "user", Email = email, Avartar = "/assets/images/avatar.jpg", Address = address, Phone = phone };
                    HttpContext.Session.SetString("UserName", username);
                    HttpContext.Session.SetString("Role", "user");
                    db.Accounts.Add(NewAcc);
                    db.SaveChanges();
                    return RedirectToAction("Account", "Admin");
                }
            }
            return View(db.Accounts.ToList());
        }
        public IActionResult EditAccount(string username, string name, string address, DateTime birthday, string phone, string email, string role)
        {
            var acc = db.Accounts.SingleOrDefault(ac => ac.Username == username);

            if (string.IsNullOrEmpty(name))
            {
                ViewBag.Error = "Account name can't not be empty";
            }
            else if (string.IsNullOrEmpty(address))
            {
                ViewBag.Error = "Address can't not be empty";
            }
            else if (string.IsNullOrEmpty(role))
            {
                ViewBag.Error = "Role can't not be empty";
            }
            else if (string.IsNullOrEmpty(email))
            {
                ViewBag.Error = "Email can't not be empty";
            }
            else if (string.IsNullOrEmpty(phone))
            {
                ViewBag.Error = "Phone can't not be empty";
            }
            else
            {

                acc.AccountName = name;
                acc.Email = email;
                acc.Address = address;
                acc.Phone = phone;
                acc.Role = role;
                db.Accounts.Add(acc);
                db.SaveChanges();
            }
            return View(db.Accounts.ToList());
        }
        public IActionResult DeleteAccount(string username)
        {
            string user = HttpContext.Session.GetString("Username");
            Account acc = LoginState.UserAcc(user);
            var useracc = db.Accounts.SingleOrDefault(db => db.Username == username);
            if (useracc == acc)
            {
                ViewBag.Error = "You can't delete yourself!!!!";
            }
            else
            {
                var deleteAcc = db.Accounts.SingleOrDefault(ad => ad.Username == username);
                if (deleteAcc != null)
                {
                    db.Comments.RemoveRange(db.Comments.Where(c => c.Username == username));
                    db.Accounts.Remove(deleteAcc);
                    db.SaveChanges();
                }
            }
            return View(db.Accounts.ToList());
        }


        public IActionResult Actor()
        {
            return View(db.Actors.ToList());
        }
        public IActionResult CreateActor(string Id, string name, string pic, string info)
        {
            if (string.IsNullOrEmpty(Id))
            {
                ViewBag.Error = "Id Actor can not be empty";
            }
            else
            {
                var actor = db.Actors.SingleOrDefault(ac => ac.Idactor == Id);
                if (actor == null)
                {
                    if (string.IsNullOrEmpty(name))
                    {
                        ViewBag.Error = "Name actor can't not be empty";
                    }
                    else if (string.IsNullOrEmpty(info))
                    {
                        ViewBag.Error = "Info actor can't not be empty";
                    }
                    else
                    {
                        actor = new Actor
                        {
                            Idactor = Id,
                            NameActor = name,
                            PicActor = pic,
                            InfoActor = info
                        };
                        db.Actors.Add(actor);
                        db.SaveChanges();
                    }
                }
            }
            return View(db.Actors.ToList());
        }
        public IActionResult EditActor(string Id, string name, string pic, string info)
        {
            var actor = db.Actors.SingleOrDefault(a => a.Idactor == Id);
            if (actor != null)
            {
                if (string.IsNullOrEmpty(name))
                {
                    ViewBag.Error = "Actor name can't not be empty";
                }

                else
                {
                    actor.NameActor = name;
                    actor.InfoActor = info;
                    actor.PicActor = pic;
                    db.SaveChanges();
                }
            }
            return View(db.Actors.ToList());

        }
        public IActionResult DeleteActor(string Id)
        {
            var actor = db.Actors.SingleOrDefault(ac => ac.Idactor == Id);
            if (actor != null)
            {
                db.ActorMovies.RemoveRange(db.ActorMovies.Where(am => am.Idactor == Id));
                db.Actors.Remove(actor);
                db.SaveChanges();
            }
            return View(db.Actors.ToList());
        }



        public IActionResult Director()
        {
            return View(db.Directors.ToList());
        }
        public IActionResult CreateDirector(string Id, string name, string pic, string info)
        {
            if (!string.IsNullOrEmpty(Id))
            {
                ViewBag.Error = "Id Director can not be empty";
            }
            else
            {
                var direc = db.Directors.SingleOrDefault(di => di.Iddirec == Id);
                if (direc == null)
                {
                    if (string.IsNullOrEmpty(name))
                    {
                        ViewBag.Error = "Name Director can't not be empty";
                    }
                    else if (string.IsNullOrEmpty(info))
                    {
                        ViewBag.Error = "Info can't not be empty";
                    }
                    else
                    {
                        direc = new Director
                        {
                            Iddirec = Id,
                            NameDirec = name,
                            PicDirec = pic,
                            InfoDirec = info
                        }; db.Directors.Add(direc);
                        db.SaveChanges();
                    }
                }
            }
            return View(db.Directors.ToList());

        }
        public IActionResult DeleteDirector(string Id)
        {
            var direc = db.Directors.SingleOrDefault(di => di.Iddirec == Id);
            if (direc != null)
            {
                db.DirectorMovies.RemoveRange(db.DirectorMovies.Where(dm => dm.Iddirec == Id));
                db.Directors.Remove(direc);
                db.SaveChanges();
            }
            return View(db.Directors.ToList());
        }
        public IActionResult Edit(string Id, string name, string pic, string info)
        {
            var direc = db.Directors.SingleOrDefault(db => db.Iddirec == Id);
            if (direc != null)
            {
                if (string.IsNullOrEmpty(name))
                {
                    ViewBag.Error = "Director Name can not be empty";
                }
                else
                {
                    direc.NameDirec = name;
                    direc.PicDirec = pic;
                    direc.InfoDirec = info;
                    db.SaveChanges();
                }
            }
            return View(db.Directors.ToList());
        }


        public IActionResult Movie()
        {
            return View(db.Movies.ToList());
        }
        public IActionResult CreateMovie(string Id, string name, string pic, int watch, float evalute, string info, string api, DateTime? upload)
        {
            var model = new Movie
            {
                Watch = 0,
                Evalute = 0,
                DateUpload = DateTime.Now,
            };
            if (string.IsNullOrEmpty(Id))
            {
                ViewBag.Error = "Id Movie can not be empty";
            }
            else
            {
                var movie = db.Movies.SingleOrDefault(mo => mo.Idmovie == Id);
                if (movie == null)
                {
                    if (!string.IsNullOrEmpty(name))
                    {
                        ViewBag.Error = "Name movie can not be empty!";
                    }
                    else if (!string.IsNullOrEmpty(api))
                    {
                        ViewBag.Error = "API can not be empty!";
                    }
                    else
                    {
                        movie = new Movie();
                        movie.Idmovie = Id;
                        movie.NameMovie = name;
                        if (pic != null) movie.PicMovie = pic;
                        if (info != null) movie.InfoMovie = info;
                        movie.Watch = 0;
                        movie.Evalute = 0;
                        movie.DateUpload = DateTime.Now;
                        movie.Api = api;
                        db.Movies.Add(movie);
                        db.SaveChanges();
                    }
                }
            }
            return View(db.Movies.ToList());
        }
        public IActionResult DeleteMovie(string Id)
        {
            var movie = db.Movies.SingleOrDefault(mo => mo.Idmovie == Id);
            if (movie != null)
            {
                db.ActorMovies.RemoveRange(db.ActorMovies.Where(am => am.Idmovie == Id));
                db.DirectorMovies.RemoveRange(db.DirectorMovies.Where(am => am.Idmovie == Id));
                db.CountryMovies.RemoveRange(db.CountryMovies.Where(am => am.Idmovie == Id));
                db.CategoryMovies.RemoveRange(db.CategoryMovies.Where(am => am.Idmovie == Id));
                db.Comments.RemoveRange(db.Comments.Where(am => am.Idmovie == Id));
                db.Movies.Remove(movie);
                db.SaveChanges();

            }
            return View(db.Movies.ToList());
        }
        public IActionResult EditMovie(string Id, string name, string pic, string info, string api, string Idactor, string Iddirector, string Idcategory, string Idcountry)
        {
            var movie = db.Movies.SingleOrDefault(db => db.Idmovie == Id);
            if (movie != null)
            {
                if (string.IsNullOrEmpty(name))
                {
                    ViewBag.Error = "Name Movie can not be empty";
                }
                else if (string.IsNullOrEmpty(api))
                {
                    ViewBag.Error = "API can not be empty";
                }
                else
                {
                    movie.NameMovie = name;
                    if (pic != null) { movie.PicMovie = pic; }
                    if (info != null) { movie.InfoMovie = info; }
                    movie.Api = api;
                    if (!string.IsNullOrEmpty(Idactor))
                    {
                        var actor = db.ActorMovies.SingleOrDefault(db => db.Idactor == Idactor && db.Idmovie == Id);
                        if (actor == null)
                        {
                            var actormovie = new ActorMovie { Idactor = Idactor, Idmovie = Id };
                            db.ActorMovies.Add(actor);

                        }
                    }
                    if (!string.IsNullOrEmpty(Iddirector))
                    {
                        var direc = db.DirectorMovies.SingleOrDefault(db => db.Iddirec == Iddirector && db.Idmovie == Id);
                        if (direc == null)
                        {
                            var direcmovie = new DirectorMovie { Iddirec = Iddirector, Idmovie = Id };
                            db.DirectorMovies.Add(direc);
                        }
                    }
                    if (!string.IsNullOrEmpty(Idcategory))
                    {
                        var cate = db.CategoryMovies.SingleOrDefault(db => db.Idcategory == Idcategory && db.Idmovie == Id);
                        if (cate == null)
                        {
                            var catemovie = new CategoryMovie { Idcategory = Idcategory, Idmovie = Id };
                            db.CategoryMovies.Add(cate);
                        }
                    }
                    if (!string.IsNullOrEmpty(Idcountry))
                    {
                        var country = db.CountryMovies.SingleOrDefault(db => db.Idcountry == Idcountry && db.Idmovie == Id);
                        if (country == null)
                        {
                            var countrymovie = new CountryMovie { Idcountry = Idcountry, Idmovie = Id };
                            db.CountryMovies.Add(country);
                        }
                    }
                    db.SaveChanges();

                }
            }
            return View(db.Movies.ToList());
        }



        public IActionResult Category()
        {
            return View(db.Categories.ToList());
        }
        public IActionResult CreateCategory(string Id, string name, string pic)
        {
            if (string.IsNullOrEmpty(Id))
            {
                ViewBag.Error = "Category Id can not be empty";
            }
            else
            {
                var category = db.Categories.SingleOrDefault(cate => cate.Idcategory == Id);
                if (category == null)
                {
                    if (string.IsNullOrEmpty(name))
                    {
                        ViewBag.Error = "Name category can not be empty";
                    }
                    else
                    {
                        category.NameCategory = name;
                        category.PicCategory = pic;
                        category.Idcategory = Id;
                        db.Categories.Add(category);
                        db.SaveChanges();
                    }
                }
            }
            return View(db.Categories.ToList());
        }
        public IActionResult DeleteCategory(string Id)
        {
            var cate = db.Categories.SingleOrDefault(cate => cate.Idcategory == Id);
            if (cate != null)
            {
                db.CategoryMovies.RemoveRange(db.CategoryMovies.Where(cate => cate.Idcategory == Id));
                db.Categories.Remove(cate);
                db.SaveChanges();
            }
            return View(db.Categories.ToList());
        }
        public IActionResult EditCategory(string Id, string name, string pic)
        {
            var cate = db.Categories.SingleOrDefault(cate => cate.Idcategory == Id);
            if (cate != null)
            {
                if (string.IsNullOrEmpty(name))
                {
                    ViewBag.Error = "Name category can not be empty";
                }
                else
                {
                    cate.NameCategory = name;
                    if (pic != null) { cate.PicCategory = pic; }
                    db.SaveChanges();
                }
            }
            return View(db.Categories.ToList());
        }



        public IActionResult Country()
        {
            return View(db.Countries.ToList());
        }
        public IActionResult CreateCountry(string Id, string name)
        {

            if (!string.IsNullOrEmpty(Id))
            {
                ViewBag.Error = "Id country can not be empty";
            }
            else
            {
                var country = db.Countries.SingleOrDefault(co => co.Idcountry == Id);
                if (country == null)
                {
                    if (!string.IsNullOrEmpty(name))
                    {
                        ViewBag.Error = "Name country can not be empty";
                    }
                    else
                    {
                        country.Idcountry = Id;
                        country.NameCountry = name;
                        db.Countries.Add(country);
                        db.SaveChanges();
                    }
                }
            }
            return View(db.Countries.ToList());
        }
        public IActionResult EditCountry(string Id, string name)
        {
            var cou = db.Countries.SingleOrDefault(co => co.Idcountry == Id);
            if(cou != null)
            {
                if(string.IsNullOrEmpty(name))
                {
                    ViewBag.Error = "Name country can not be empty";
                }
                else
                {
                    cou.NameCountry = name;
                    db.SaveChanges();
                }
            }return View(db.Countries.ToList());
        }
        public IActionResult DeleteCountry(string Id)
        {
            var cou = db.Countries.SingleOrDefault(co => co.Idcountry == Id);
            if(cou != null)
            {
                db.CountryMovies.RemoveRange(db.CountryMovies.Where(co => co.Idcountry == Id));
                db.Countries.Remove(cou);
                db.SaveChanges();
            }return View(db.Countries.ToList());
        }
    }
}
