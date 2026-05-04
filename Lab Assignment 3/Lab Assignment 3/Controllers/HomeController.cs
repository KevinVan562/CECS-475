using Lab_Assignment_3.Interfaces;
using Lab_Assignment_3.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab_Assignment_3.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHolidaysApiService _holidaysApiService;
        public HomeController(IHolidaysApiService holidaysApiService)
        {
            _holidaysApiService = holidaysApiService;
        }
        public async Task<IActionResult> Index(string countryCode, int year)
        {
            List<HolidayModel> holidays = new List<HolidayModel>();

            if (year > 0 && !string.IsNullOrEmpty(countryCode))
            {
                holidays = await _holidaysApiService.GetHolidays(countryCode, year);
            }

            return View(holidays);
        }

        // Part 2: Ajax
        [HttpGet]
        public async Task<JsonResult> GetHolidaysAjax(string countryCode, int year)
        {
            var holidays = await _holidaysApiService.GetHolidays(countryCode, year);
            return Json(holidays);
        }
    }
}
