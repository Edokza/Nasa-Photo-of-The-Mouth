using NasaPhoto.Application.Common;
using NasaPhoto.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NasaPhoto.Application.Interfaces
{
    public interface IApodService
    {
        Task<ServiceResult<List<Apod>>> GetApodsByMonthAsync(int year, int month);
        Task<ServiceResult<Apod?>> GetApodByDateAsync(DateTime date);
    }
}
