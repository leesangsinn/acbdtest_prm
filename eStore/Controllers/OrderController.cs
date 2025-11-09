using Microsoft.AspNetCore.Mvc;

namespace eStore.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Create()
        {
            return View();
        }
        public IActionResult Edit()
        {
            return View();
        }
        public IActionResult Details()
        {
            return View();
        }

        public IActionResult ViewStatistic()
        {
            return View();
        }
        public IActionResult GetOrdersUser()
        {
            return View();
        }
        
    }
}
