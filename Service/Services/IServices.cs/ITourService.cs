using Domain.Filters;
using Domain.Results;
using Service.DTOs.Tour;

namespace Service.Services.IServices;

public interface ITourService
{
    TourDto GetById(int id);
    List<TourDto> GetAll();
    List<TourDto> SearchTours(string word);
    List<TourDto> FilterTours(TourFilter filter);
    void CheckDuplicate(int id, TourCreateDto dto);
    void CheckDelete(int id);
    int Create(TourCreateDto dto);
    void Update(int id, TourUpdateDto dto);
    void Delete(int id);
    int GetAvailableSeats(int tourId);
    List<MostBookedTourResult> GetMostBookedTours(int topCount);
}