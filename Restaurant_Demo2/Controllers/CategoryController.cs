using Microsoft.AspNetCore.Mvc;
using Restaurant_Demo2.Models;
using Restaurant_Demo2.Repo.Interfaces;

namespace Restaurant_Demo2.Controllers
{
    public class CategoryController : Controller
    {
        readonly ICategoryRepo repo;
        public CategoryController(ICategoryRepo repo)
        {
            this.repo = repo;
        }

        public IActionResult Index()
        {
            var v = repo.GetAll();
            return View(v);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(Category category)
        {
            if (ModelState.IsValid)
            {
                repo.Add(category);
                repo.Save();
                return RedirectToAction("Index");
            }
            return View(category);
        }
        [HttpGet]
        public IActionResult Edit(int id) { 
            var v = repo.GetById(id);
            return View(v);
        }
        [HttpPost]
        public IActionResult Edit(Category category)
        {
            repo.Update(category);
            repo.Save();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id) { 
            repo.Delete(id);
            repo.Save();
            return RedirectToAction("Index");
        }
    }
}
