using Microsoft.AspNetCore.Mvc;
using TravelApp.Models;

namespace TravelApp.Controllers
{
    public class TourController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Destinations = DataStore.Destinations;
            ViewBag.Packages = DataStore.Packages;
            ViewBag.Hotels = DataStore.Hotels;
            ViewBag.Bookings = DataStore.Bookings;

            return View();
        }
    }
}