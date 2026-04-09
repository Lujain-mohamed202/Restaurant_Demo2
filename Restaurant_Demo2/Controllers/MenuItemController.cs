using Microsoft.AspNetCore.Mvc;
using Restaurant_Demo2.Models;
using Restaurant_Demo2.Repo.Interfaces;
using Restaurant_Demo2.View_Models;

namespace Restaurant_Demo2.Controllers
{
    public class MenuItemController : Controller
    {
        readonly IMenuItemRepo repo;
        readonly ICategoryRepo Catrepo;

        public MenuItemController(IMenuItemRepo repo, ICategoryRepo Catrepo)
        {
            this.repo = repo;
            this.Catrepo = Catrepo;
        }

        public IActionResult Index()
        {
            var v = repo.GetAll();
            return View(v);
        }

        [HttpGet]
        public IActionResult Add()
        {
            var vm = new MenuItemVM
            {
                Categories = Catrepo.GetAll(),

            };
            return View(vm);
        }
        [HttpPost]
        public IActionResult Add(MenuItemVM vm)
        {
            {
                var m = new MenuItem
                {
                    MenuItemId = vm.MenuItemId,
                    MenuItemName = vm.MenuItemName,
                    Price = vm.Price,
                    CategoryId = vm.CategoryId,
                };
                repo.Add(m);
                repo.Save();
                return RedirectToAction("Index");
            }
        }
    }
}
