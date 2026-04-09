using Microsoft.AspNetCore.Mvc;
using Restaurant_Demo2.Models;
using Restaurant_Demo2.Repo.Implementations;
using Restaurant_Demo2.Repo.Interfaces;
using Restaurant_Demo2.View_Models;

namespace Restaurant_Demo2.Controllers
{
    public class OrderController : Controller
    {
        readonly IMenuItemRepo repo;
        readonly IOrderRepo Ordrepo;

        public OrderController(IMenuItemRepo repo, IOrderRepo Ordrepo)
        {
            this.repo = repo;
            this.Ordrepo = Ordrepo;
           
        }

        public IActionResult Index()
        {
            var v = Ordrepo.GetAll();
            return View(v);
        }

        [HttpGet]
        public IActionResult Add()
        {
            var vm = new OrderVM
            {
                MenuItems = repo.GetAll()

            };
            return View(vm);
        }
        [HttpPost]
        public IActionResult Add(OrderVM vm)
        {
            {
                var b = new Order
                {
                 Quantity = vm.Quantity,
                 MenuItemId=vm.MenuItemId,


                };
                Ordrepo.Add(b);
                repo.Save();
                return RedirectToAction("Index");
            }
        }
    }
}
