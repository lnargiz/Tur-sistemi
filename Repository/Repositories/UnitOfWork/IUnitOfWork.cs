using Repository.Repositories.IRepositories;

namespace Repository.UnitOfWork;

public interface IUnitOfWork
{
    ITourRepository Tours { get; }
    IBookingRepository Bookings { get; }
    IUserRepository Users { get; }

    void SaveChanges();
    void RunTransaction(Action operation);
}