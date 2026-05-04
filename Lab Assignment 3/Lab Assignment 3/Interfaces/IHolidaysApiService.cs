using Lab_Assignment_3.Models;

namespace Lab_Assignment_3.Interfaces
{
    public interface IHolidaysApiService
    {
        Task<List<HolidayModel>> GetHolidays(string countryCode, int year);
    }
}
