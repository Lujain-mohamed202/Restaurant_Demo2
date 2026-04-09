using Microsoft.EntityFrameworkCore;
using Restaurant_Demo2.Data;
using Restaurant_Demo2.Models;
using Restaurant_Demo2.Repo.Interfaces;

namespace Restaurant_Demo2.Repo.Implementations
{
    public class MenuItemRepo : IMenuItemRepo

    {
        readonly AppDbContext db;
        public MenuItemRepo(AppDbContext db)
        {
            this.db = db;
        }
        public void Add(MenuItem menu)
        {
            db.MenuItems.Add(menu);
        }

        public void Delete(int id)
        {
            var g = db.MenuItems.Find(id);
            db.MenuItems.Remove(g);
        }

        public List<MenuItem> GetAll()
        {
           var a  = db.MenuItems.Include(a=>a.Category).ToList();
            return a;
        }

        public MenuItem GetById(int id)
        {
            return db.MenuItems.Find(id);
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void Update(MenuItem menu)
        {
           db.MenuItems.Update(menu);
        }
    }
}
