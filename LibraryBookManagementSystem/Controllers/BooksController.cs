using LibraryBookManagementSystem.Context;
using LibraryBookManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryBookManagementSystem.Controllers
{
    public class BooksController : Controller
    {
       LibraryContext  lb = new LibraryContext();



        public IActionResult PDate(DateTime PublicationDate)
        {
            if (PublicationDate.Year > 1800 && PublicationDate.Year < 2025)
                return Json(true);
            return Json(false);
        }
        public IActionResult GetAll()
        {
            var books = lb.books.Include(b => b.Author).ToList();

            return View(books);
        }

        public IActionResult GetById(int id)
        {
            var book = lb.books.Include(b => b.Author).FirstOrDefault(l => l.Id == id);
            if (book != null)
                return View(book);
            else
                return Content("book Not Found");
        }

        public IActionResult Create()
        {
            ViewBag.Authors = lb.Authors.ToList(); 
            return View();
        }
        [HttpPost]
        public IActionResult Create(Book book)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Authors = lb.Authors.ToList();
                return View(book);
            }

            lb.books.Add(book);
            lb.SaveChanges();
            return RedirectToAction(nameof(GetAll));
        }


        public IActionResult Edit(int id)
        {
            var book = lb.books.Find(id);
            if (book == null) return NotFound();

            ViewBag.Authors = lb.Authors.ToList();
            return View(book);
        }

        [HttpPost]
        public IActionResult Edit(Book book)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Authors = lb.Authors.ToList();
                foreach (var entry in ModelState)
                {
                    var key = entry.Key;
                    var errors = entry.Value.Errors;
                    foreach (var error in errors)
                    {
                        Console.WriteLine($"Property: {key}, Error: {error.ErrorMessage}");
                    }
                }
                return View(book);
            }

            lb.Update(book);
            lb.SaveChanges();
            return RedirectToAction(nameof(GetAll));
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            var book = lb.books.Find(id);
            if (book == null) return NotFound();

            lb.books.Remove(book);
            lb.SaveChanges();
            return RedirectToAction(nameof(GetAll));
        }
    }
}
