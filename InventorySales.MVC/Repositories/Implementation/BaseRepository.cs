using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Repositories.Abstract;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using System.Linq.Expressions;

namespace InventorySales.MVC.Repositories.Implementation
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        private readonly DatabaseContext ctx;
        public BaseRepository(DatabaseContext ctx)
        {
            this.ctx = ctx;
        }
        public bool Create(T entity)
        {
            try
            {
                ctx.Set<T>().Add(entity);
                ctx.SaveChanges();
                return true;
            }
            catch(Exception ex)
            {
                return false;
            }
        }

        public bool Delete(T entity)
        {
            try
            {
                ctx.Set<T>().Remove(entity);
                ctx.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool Update(T entity)
        {
            try
            {
                ctx.Set<T>().Update(entity);
                ctx.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public async Task<T?> FindByIdAsync(int id) 
        {
            return await ctx.Set<T>().FindAsync(id);
        }
        public T? FindById(int id)
        {
           return ctx.Set<T>().Find(id);
        }

        public IQueryable<T> GetAll()
        {
            return ctx.Set<T>().AsNoTracking();
        }

        public IQueryable<T> GetAll(Expression<Func<T, bool>> expression)
        {
            return ctx.Set<T>().Where(expression).AsNoTracking();

        }

        public async Task<List<T>> GetAllAsync()
        {
            return await ctx.Set<T>().ToListAsync();
        }

        public async Task<List<T>> GetAllAsync(Expression<Func<T, bool>> expression)
        {
            return await ctx.Set<T>().Where(expression).ToListAsync();
        }
        public async Task<string> ExecuteScalarStoredProcedureAsync(string storedProcedureName, DbTransaction transaction, params SqlParameter[] parameters)
        {
            using (var command = ctx.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = storedProcedureName;
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddRange(parameters);
                command.Transaction = transaction; // Associate the command with the transaction
                ctx.Database.OpenConnection();
                var result = await command.ExecuteScalarAsync();
                return result?.ToString();
            }
        }

        public async Task<List<Dictionary<string, object>>> ExecuteQueryViewAsync(string viewName)
        {
            var result = new List<Dictionary<string, object>>();

            using (var command = ctx.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = $"SELECT * FROM {viewName}";
                command.CommandType = System.Data.CommandType.Text;

                if (ctx.Database.GetDbConnection().State != System.Data.ConnectionState.Open)
                {
                    await ctx.Database.GetDbConnection().OpenAsync();
                }

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var row = new Dictionary<string, object>();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            row[reader.GetName(i)] = reader.GetValue(i);
                        }
                        result.Add(row);
                    }
                }
            }

            return result;
        }

        public void DeleteRange(IEnumerable<T> entities)
        {
            try
            {
                ctx.Set<T>().RemoveRange(entities);
                ctx.SaveChanges();
            }
            catch (Exception ex)
            {
                // Log or handle the exception as needed
                throw; // Or handle the exception according to your needs
            }
        }

        public async Task<bool> SaveChangesAsync()
        {
            try
            {
                await ctx.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                // Log or handle the exception as needed
                return false;
            }
        }

    }

}
