using NasaPhoto.Application.Common;
using NasaPhoto.Application.Interfaces;
using NasaPhoto.Domain;

namespace NasaPhoto.Tests.Fakes;

public class FakeApodService : IApodService
{
    public Task<ServiceResult<List<Apod>>> GetApodsByMonthAsync(int year, int month)
    {
        var data = new List<Apod>
        {
            new Apod
            {
                Title = "Test",
                Date = new DateTime(year, month, 1),
                Media_Type = "image",
                Url = "test.jpg",
                Explanation = "Test explanation"
            }
        };

        return Task.FromResult(ServiceResult<List<Apod>>.Ok(data));
    }

    public Task<ServiceResult<Apod?>> GetApodByDateAsync(DateTime date)
    {
        var data = new Apod
        {
            Title = "Test",
            Date = date,
            Media_Type = "image",
            Url = "test.jpg",
            Explanation = "Test explanation"
        };

        return Task.FromResult(ServiceResult<Apod?>.Ok(data));
    }
}