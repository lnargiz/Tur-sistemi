using Repository.Data;
using Domain.Models;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories;

public class UserRepository:BaseRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }
    
    public User? FindByEmail(string email)
    {
        return Items.FirstOrDefault(u => u.Email == email);
    }
}