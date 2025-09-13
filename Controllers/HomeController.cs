using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ToDo.Models;
using System.Collections.Generic;  // Add this for List<T>

namespace To_Do_2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            // Through ViewData
            // ViewData["Task"] = "Learn dot net";
            // ViewData["Description"] = "Getting started in web Development";
            // ViewData["status"] = "Done";

            // // Through ViewBag
            // ViewBag.Task1 = "start project";
            // ViewBag.Description1 = "start TODO List project";
            // ViewBag.status1 = "InProgress";

            // // Through ViewModel - create list of Tasklist objects
            // List<Tasklist> tasklist = new()
            // {
            //     new Tasklist{task="learn dot net", Description="starting my journey on web development", status="done"},
            //     new Tasklist{task="build a project", Description="start a new ToDo list project", status="inprogress"},
            //     new Tasklist
            //     {
            //         task="push to github",
            //         Description="push to github and make it publicly available",
            //         status="ToDo"
            //     },
            // };

            // Return the list to the view
            return View(new tasklist());
        }

        [HttpPost]
        public IActionResult Privacy(Tasklist newTask)
        {
            if (ModelState.IsValid)
            {
                // You can save the new task to a database or a list here
                // For now, just return the submitted task to the view
                return View(newTask);
            }

            // If model validation fails, return view with model to show errors
            return View(newTask);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    internal class tasklist
    {
        public tasklist()
        {
        }
    }
}
