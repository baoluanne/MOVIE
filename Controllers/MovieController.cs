using Microsoft.AspNetCore.Mvc;
using MOVIE.Models;
using System;
using System.Linq;

namespace MOVIE.Controllers
{
    public class MovieController : Controller
    {
        MOVIEContext db = new();
        public IActionResult Index()
        {
            return View(db.Movies.ToList());
        }
        public IActionResult Category(string id, string pic)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrWhiteSpace(id))
            {
                return RedirectToAction("Index", "Home");
            }

            var category = db.Categories.SingleOrDefault(c => c.Idcategory == id);

            if (category == null)
            {
                return RedirectToAction("Index", "Home");
            }
            ViewData["PicCategory"] = pic;
            return View(category);
        }
        public IActionResult Country(string id)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrWhiteSpace(id))
            {
                return RedirectToAction("Index", "Home");
            }

            var country = db.Countries.SingleOrDefault(c => c.Idcountry == id);

            if (country == null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(country);
        }
        public IActionResult Actor(string id)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrWhiteSpace(id))
            {
                return RedirectToAction("Index", "Home");
            }

            var actor = db.Actors.SingleOrDefault(c => c.Idactor == id);

            if (actor == null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(actor);
        }
        public IActionResult Director(string id)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrWhiteSpace(id))
            {
                return RedirectToAction("Index", "Home");
            }

            var director = db.Directors.SingleOrDefault(c => c.Iddirec == id);

            if (director == null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(director);
        }
        public IActionResult Movie(string id)
        {
            var movie = db.Movies.SingleOrDefault(m => m.Idmovie == id);
            if (movie != null)
            {
                Console.WriteLine(movie.Watch);
                movie.Watch++;
                db.Movies.Update(movie);
                db.SaveChanges();
                return View(movie);
            }
            return RedirectToAction("Index", "Home");
        }
       
    }
}
