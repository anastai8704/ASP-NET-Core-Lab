using Microsoft.AspNetCore.Mvc;
using TravelApp.Models;

namespace TravelApp.Controllers
{
    public class PackageController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Data = DataStore.Packages;
            return View();
        }

        [HttpPost]
        public IActionResult Add(string name, string price, string duration, string services)
        {
            DataStore.Packages.Add(name + " | ₹" + price + " | " + duration + " days");
            return RedirectToAction("Index");
        }
    }
}