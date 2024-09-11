using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Repositories.Abstract;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using System.Linq.Expressions;

public class BaseRepository<T> : IBaseRepository<T> where T : class
{
    private readonly DatabaseContext _context;
    private readonly ILogger<BaseRepository<T>> _logger;

    public BaseRepository(DatabaseContext context, ILogger<BaseRepository<T>> logger)
    {
        _context = context;
        _logger = logger;
    }

    public bool Create(T entity)
    {
        try
        {
            _context.Set<T>().Add(entity);
            _context.SaveChanges();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating entity.");
            return false;
        }
    }

    public bool Delete(T entity)
    {
        try
        {
            _context.Set<T>().Remove(entity);
            _context.SaveChanges();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting entity.");
            return false;
        }
    }

    public bool Update(T entity)
    {
        try
        {
            _context.Set<T>().Update(entity);
            _context.SaveChanges();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating entity.");
            return false;
        }
    }

    public async Task<T?> FindByIdAsync(int id)
    {
        return await _context.Set<T>().FindAsync(id);
    }

    public T? FindById(int id)
    {
        return _context.Set<T>().Find(id);
    }

    public IQueryable<T> GetAll()
    {
        return _context.Set<T>().AsNoTracking();
    }

    public IQueryable<T> GetAll(Expression<Func<T, bool>> expression)
    {
        return _context.Set<T>().Where(expression).AsNoTracking();
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await _context.Set<T>().ToListAsync();
    }

    public async Task<List<T>> GetAllAsync(Expression<Func<T, bool>> expression)
    {
        return await _context.Set<T>().Where(expression).ToListAsync();
    }

    public async Task<string> ExecuteScalarStoredProcedureAsync(string storedProcedureName, DbTransaction transaction, params SqlParameter[] parameters)
    {
        using (var command = _context.Database.GetDbConnection().CreateCommand())
        {
            command.CommandText = storedProcedureName;
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddRange(parameters);
            command.Transaction = transaction;
            _context.Database.OpenConnection();
            var result = await command.ExecuteScalarAsync();
            return result?.ToString();
        }
    }

    public async Task<List<Dictionary<string, object>>> ExecuteQueryViewAsync(string viewName)
    {
        var result = new List<Dictionary<string, object>>();

        using (var command = _context.Database.GetDbConnection().CreateCommand())
        {
            command.CommandText = $"SELECT * FROM {viewName}";
            command.CommandType = System.Data.CommandType.Text;

            if (_context.Database.GetDbConnection().State != System.Data.ConnectionState.Open)
            {
                await _context.Database.GetDbConnection().OpenAsync();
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
            _context.Set<T>().RemoveRange(entities);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting a range of entities.");
            throw;
        }
    }

    public async Task<bool> SaveChangesAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while saving changes.");
            return false;
        }
    }
}
