using System.ComponentModel;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq.Expressions;
using System.Security.Principal;

namespace InventorySales.MVC.Repositories.Abstract
{
    public interface IBaseRepository<T>
    {
        IQueryable<T> GetAll();
        Task<List<T>> GetAllAsync();
        IQueryable<T> GetAll(Expression<Func<T, bool>> expression);
        Task<List<T>> GetAllAsync(Expression<Func<T, bool>> expression);
        Task<T?> FindByIdAsync(int id);
        T? FindById(int id);
        bool Create(T entity);
        bool Update(T entity);
        bool Delete(T entity);
        void DeleteRange(IEnumerable<T> entities);        
        Task<List<Dictionary<string, object>>> ExecuteQueryViewAsync(string viewName);
        Task<bool> SaveChangesAsync();
    }
}
