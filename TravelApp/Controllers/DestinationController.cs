using Microsoft.AspNetCore.Mvc;
using TravelApp.Models;

namespace TravelApp.Controllers
{
    public class DestinationController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Data = DataStore.Destinations;
            return View();
        }

        [HttpPost]
        public IActionResult Add(string name, string image, string description)
        {
            DataStore.Destinations.Add(name + " - " + description);
            return RedirectToAction("Index");
        }
    }
}