using Restaurant_Demo2.Data;
using Restaurant_Demo2.Models;
using Restaurant_Demo2.Repo.Interfaces;

namespace Restaurant_Demo2.Repo.Implementations
{
    public class CategoryRepo : ICategoryRepo
    {
        readonly AppDbContext db;
        public CategoryRepo(AppDbContext db)
        {
            this.db = db;
        }
        public void Add(Category category)
        {
            db.Categories.Add(category);
        }

        public void Delete(int id)
        {
            var g = db.Categories.Find(id);
            db.Categories.Remove(g);
        }

        public List<Category> GetAll()
        {
            return db.Categories.ToList();
        }

        public Category GetById(int id)
        {
            return db.Categories.Find(id);
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void Update(Category category)
        {
            db.Categories.Update(category);
            
        }
    }
}
