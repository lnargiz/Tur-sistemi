using Domain.Filters;
using Service.DTOs.Booking;

namespace Service.Services.IServices;

public interface IBookingService
{
    BookingDto GetById(int id);
    List<BookingDto> GetAll();
    List<BookingDto> SearchBookings(string word);
    List<BookingDto> FilterBookings(BookingFilter filter);
    BookingReceipt Create(BookingCreateDto dto);
    void Update(int id, BookingUpdateDto dto);
    void Delete(int id);
    bool CancelBooking(int bookingId);
    List<BookingDto> GetBookingsByTour(int tourId);
}