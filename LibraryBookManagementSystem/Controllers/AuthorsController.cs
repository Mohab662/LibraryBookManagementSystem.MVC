using LibraryBookManagementSystem.Context;
using LibraryBookManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryBookManagementSystem.Controllers
{
    public class AuthorsController : Controller
    {
        LibraryContext lb = new LibraryContext();


        public IActionResult DOB(DateTime dateOfBirth)
        {
            if (dateOfBirth.Year > 1800 && dateOfBirth.Year < 2010)
                return Json(true);
            return Json(false);
        }
        public IActionResult GetAll()
        {
            var authors = lb.Authors.Include(a => a.Books).ToList();
            return View(authors);
        }


        public IActionResult GetById(int id)
        {
            var author = lb.Authors.Include(a => a.Books).FirstOrDefault(a => a.Id == id);
            if (author == null) return NotFound();
            return View(author);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Author author)
        {
            if (!ModelState.IsValid)
            {
                return View(author);
            }

            lb.Authors.Add(author);
            lb.SaveChanges();
            return RedirectToAction(nameof(GetAll));
        }


        public IActionResult Edit(int id)
        {
            var author = lb.Authors.Find(id);
            if (author == null) return NotFound();
            return View(author);
        }

        [HttpPost]
        public IActionResult Edit(Author author)
        {
            if (!ModelState.IsValid)
            {
                return View(author);
            }

            lb.Update(author);
            lb.SaveChanges();
            return RedirectToAction(nameof(GetAll));
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            var author = lb.Authors.Find(id);
            if (author == null) return NotFound();

            lb.Authors.Remove(author);
            lb.SaveChanges();
            return RedirectToAction(nameof(GetAll));
        }
    }
}