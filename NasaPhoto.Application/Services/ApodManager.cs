using NasaPhoto.Application.Common;
using NasaPhoto.Application.Interfaces;
using NasaPhoto.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NasaPhoto.Application.Services
{
    public class ApodManager : IApodService
    {
        private readonly IApodService _apodRepository;

        public ApodManager(IApodService apodRepository)
        {
            _apodRepository = apodRepository;
        }

        public async Task<ServiceResult<List<Apod>>> GetApodsByMonthAsync(int year, int month)
        {
            var minDate = new DateTime(1995, 6, 16);
            var maxDate = DateTime.Today;

            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            if (startDate < minDate)
                return ServiceResult<List<Apod>>.Fail("NASA APOD available from June 16, 1995.");

            if (endDate > maxDate)
                endDate = maxDate;

            var result = await _apodRepository.GetApodsByMonthAsync(year, month);

            return result;
        }

        public async Task<ServiceResult<Apod?>> GetApodByDateAsync(DateTime date)
        {
            if (date < new DateTime(1995, 6, 16))
                return ServiceResult<Apod?>.Fail("NASA APOD available from June 16, 1995.");

            if (date > DateTime.Today)
                return ServiceResult<Apod?>.Fail("Future date not allowed.");

            return await _apodRepository.GetApodByDateAsync(date);
        }
    }
}
