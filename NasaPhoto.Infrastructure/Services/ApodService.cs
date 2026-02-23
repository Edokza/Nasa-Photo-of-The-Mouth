using NasaPhoto.Application.Common;
using NasaPhoto.Application.Interfaces;
using NasaPhoto.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace NasaPhoto.Infrastructure.Services
{
    public class ApodService : IApodService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public ApodService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["Nasa:ApiKey"];
        }

        public async Task<ServiceResult<List<Apod>>> GetApodsByMonthAsync(int year, int month)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            if (endDate > DateTime.Today)
            {
                endDate = DateTime.Today;
            }

            var url =
                $"https://api.nasa.gov/planetary/apod?api_key={_apiKey}" +
                $"&start_date={startDate:yyyy-MM-dd}" +
                $"&end_date={endDate:yyyy-MM-dd}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return ServiceResult<List<Apod>>.Fail("NASA service temporarily unavailable.");

            var json = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var data = JsonSerializer.Deserialize<List<Apod>>(json, options)
                       ?? new List<Apod>();

            return ServiceResult<List<Apod>>.Ok(data);
        }

        public async Task<ServiceResult<Apod?>> GetApodByDateAsync(DateTime date)
        {
            var url =
                $"https://api.nasa.gov/planetary/apod?api_key={_apiKey}" +
                $"&date={date:yyyy-MM-dd}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return ServiceResult<Apod?>.Fail("NASA service temporarily unavailable.");
            }

            var json = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var result = JsonSerializer.Deserialize<Apod>(json, options);

            if (result == null)
            {
                return ServiceResult<Apod?>.Fail("No data found.");
            }

            return ServiceResult<Apod?>.Ok(result);
        }
    }
}
