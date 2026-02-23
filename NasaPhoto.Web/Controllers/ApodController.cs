using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NasaPhoto.Application.Interfaces;
using NasaPhoto.Domain;
using NasaPhoto.Web.Extensions;
using NasaPhoto.Web.ViewModels;
using System.Reflection;

namespace NasaPhoto.Web.Controllers
{
    public class ApodController : Controller
    {
        private readonly IApodService _apodService;

        public ApodController(IApodService apodService)
        {
            _apodService = apodService;
        }

        public IActionResult Index()
        {
            var model = new ApodSearchViewModel();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(ApodSearchViewModel model)
        {
            model.HasSearched = true;

            var result = await _apodService
                .GetApodsByMonthAsync(model.Year, model.Month);

            if (!result.Success)
            {
                ModelState.AddModelError("", result.ErrorMessage!);
                return View(model);
            }

            model.Results = result.Data!;
            model.CurrentPage = 1;

            HttpContext.Session.SetObject("ApodResults", model.Results);
            HttpContext.Session.SetInt32("Year", model.Year);
            HttpContext.Session.SetInt32("Month", model.Month);

            return View(model);
        }
        [HttpGet]
        public IActionResult Index(int page = 1)
        {
            var results = HttpContext.Session.GetObject<List<Apod>>("ApodResults");

            if (results == null)
                return View(new ApodSearchViewModel());

            var model = new ApodSearchViewModel
            {
                Year = HttpContext.Session.GetInt32("Year") ?? 0,
                Month = HttpContext.Session.GetInt32("Month") ?? 0,
                Results = results,
                CurrentPage = page,
                HasSearched = true
            };

            return View(model);
        }
        public async Task<IActionResult> Detail(DateTime date)
        {
            var result = await _apodService.GetApodByDateAsync(date);

            if (result == null)
            {
                ModelState.AddModelError("", result.ErrorMessage!);
                return RedirectToAction("Index");
            }

            return View(result.Data);
        }
    }
}
