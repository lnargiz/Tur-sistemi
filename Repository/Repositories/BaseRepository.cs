using Repository.Data;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories;

public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
{
    protected readonly DbSet<T> Items;
    public BaseRepository(AppDbContext context)
    {
        Items = context.Set<T>();
    }

    public T? GetById(int id)
    {
        return Items.AsNoTracking().FirstOrDefault(x => x.Id == id);
    }

    public List<T> GetAll()
    {
        return Items.OrderBy(x => x.Id).ToList();
    }

    public void Create(T item)
    {
        Items.Add(item);
    }

    public void Update(T item)
    {
        Items.Update(item);
    }
    
    public void Delete(T item)
    {
        Items.Remove(item);
    }
}