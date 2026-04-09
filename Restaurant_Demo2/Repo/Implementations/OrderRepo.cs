using Microsoft.EntityFrameworkCore;
using Restaurant_Demo2.Data;
using Restaurant_Demo2.Models;
using Restaurant_Demo2.Repo.Interfaces;

namespace Restaurant_Demo2.Repo.Implementations
{
    public class OrderRepo : IOrderRepo
    {
        readonly AppDbContext db;
        public OrderRepo(AppDbContext db)
        {
            this.db = db;
        }
        public void Add(Order order)
        {
           db.Orders.Add(order);
        }

        public void Delete(int id)
        {
            var g = db.Orders.Find(id);
            db.Orders.Remove(g);
        }

        public List<Order> GetAll()
        {
            var x = db.Orders.Include(m=>m.MenuItem).ToList();
            return x;
        }

        public Order GetById(int id)
        {
            return db.Orders.Find(id);
        }

        public void Save()
        {
           db.SaveChanges();
        }

        public void Update(Order order)
        {
          db.Orders.Update(order);
        }
    }
}
