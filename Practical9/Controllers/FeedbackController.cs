using Microsoft.AspNetCore.Mvc;
using Practical9.Models;
using System.Linq;
using System;

namespace Practical9.Controllers
{
    public class FeedbackController : Controller
    {
        private readonly AppDbContext _context;

        public FeedbackController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.Feedbacks.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Feedback f)
        {
            if (ModelState.IsValid)
            {
                f.Date = DateTime.Now;
                _context.Feedbacks.Add(f);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(f);
        }

        public IActionResult Edit(int id)
        {
            return View(_context.Feedbacks.Find(id));
        }

        [HttpPost]
        public IActionResult Edit(Feedback f)
        {
            _context.Feedbacks.Update(f);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var data = _context.Feedbacks.Find(id);
            _context.Feedbacks.Remove(data);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}