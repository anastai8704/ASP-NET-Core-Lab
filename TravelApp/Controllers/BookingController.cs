using Microsoft.AspNetCore.Mvc;
using TravelApp.Models;

namespace TravelApp.Controllers
{
    public class BookingController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Data = DataStore.Bookings;
            return View();
        }

        [HttpPost]
        public IActionResult Add(string name, string date, string place, string people)
        {
            DataStore.Bookings.Add(name + " | " + place + " | " + people + " persons");
            return RedirectToAction("Index");
        }
    }
}