using Microsoft.AspNetCore.Mvc;
using TravelApp.Models;

namespace TravelApp.Controllers
{
    public class HotelController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Data = DataStore.Hotels;
            return View();
        }

        [HttpPost]
        public IActionResult Add(string name, string location, string rating, string amenities, string room)
        {
            DataStore.Hotels.Add(name + " | " + location + " | ⭐" + rating);
            return RedirectToAction("Index");
        }
    }
}