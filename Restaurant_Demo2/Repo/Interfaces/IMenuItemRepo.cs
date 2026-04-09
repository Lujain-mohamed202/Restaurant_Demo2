using Restaurant_Demo2.Models;

namespace Restaurant_Demo2.Repo.Interfaces
{
    public interface IMenuItemRepo
    {
        public List<MenuItem> GetAll();
        public MenuItem GetById(int id);
        public void Add(MenuItem menu);
        public void Update(MenuItem menu);
        public void Delete(int id);
        public void Save();
    }
}
