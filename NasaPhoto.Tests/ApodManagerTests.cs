using NasaPhoto.Application.Services;
using NasaPhoto.Tests.Fakes;
using Xunit;

namespace NasaPhoto.Tests;

public class ApodManagerTests
{
    private readonly ApodManager _manager;

    public ApodManagerTests()
    {
        var fake = new FakeApodService();
        _manager = new ApodManager(fake);
    }

    [Fact]
    public async Task Should_Fail_When_Date_Before_1995()
    {
        var result = await _manager.GetApodsByMonthAsync(1990, 1);

        Assert.False(result.Success);
        Assert.Contains("1995", result.ErrorMessage);
    }

    [Fact]
    public async Task Should_Fail_When_Date_In_Future()
    {
        var future = DateTime.Today.AddMonths(1);

        var result = await _manager.GetApodByDateAsync(future);

        Assert.False(result.Success);
    }

    [Fact]
    public async Task Should_Succeed_With_Valid_Date()
    {
        var result = await _manager.GetApodsByMonthAsync(2020, 1);

        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.NotEmpty(result.Data);
    }

    [Fact]
    public async Task Should_Return_Data_For_Valid_Detail()
    {
        var result = await _manager.GetApodByDateAsync(DateTime.Today.AddDays(-1));

        Assert.True(result.Success);
        Assert.NotNull(result.Data);
    }
}