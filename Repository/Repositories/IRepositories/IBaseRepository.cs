using Domain.Models;

namespace Repository.Repositories.IRepositories;

public interface IBaseRepository <T> where T : BaseEntity
{
    T? GetById(int id);
    List<T> GetAll();
    void Create(T item);
    void Update(T item);
    void Delete(T item);
    
}