using Restaurant_Demo2.Data;
using Restaurant_Demo2.Models;

namespace Restaurant_Demo2.Repo.Interfaces
{
    public interface ICategoryRepo
    {
        public List<Category> GetAll();
        public Category GetById(int id);
        public void Add(Category category);
        public void Update(Category category);
        public void Delete(int id);
        public void Save();
    }
}
