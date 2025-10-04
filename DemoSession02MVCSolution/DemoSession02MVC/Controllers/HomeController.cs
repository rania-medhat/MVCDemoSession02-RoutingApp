using DemoSession02MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace DemoSession02MVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            //return View(); //return view with the same name (Index)
            //return View("Index"); //return view with the specific name (Index)
            //return View("Index",new Movie()); //return view with the same name (Index) and model
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult ContactUs()
        {
            return View();
        }
        public IActionResult AboutUs()
        {
            return View();
        }
    }
}
