using Microsoft.AspNetCore.Mvc;
using nigers.Model;
using nigers.Repositories;

namespace nigers.Controllers
{
    public class HomeController : Controller
    {
        private readonly CarRepository _carRepository;
        public HomeController()
        {
            _carRepository = new CarRepository();
        }

        public IActionResult Index()
        {
            var cats = _carRepository.Get();

            return View(cats);
        }

        public IActionResult Details(int id)
        {
            var cat = _carRepository.GetById(id);

            return View(cat);
        }
    }
}
