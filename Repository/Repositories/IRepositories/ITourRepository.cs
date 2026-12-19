using Domain.Models;
using Domain.Filters;
using Domain.Results;

namespace Repository.Repositories.IRepositories;

public interface ITourRepository : IBaseRepository<Tour>
{
    bool Duplicate(Tour tour);
    List<Tour> SearchTours(string word);
    List<Tour> FilterTours(TourFilter f);
    List<MostBookedTourResult> GetMostBookedTours(int topCount);
    
}