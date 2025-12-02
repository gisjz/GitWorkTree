using FluentAssertions;
using GitWorktree.Api.Controllers;
using GitWorktree.Api.Models;
using Microsoft.Extensions.Logging;
using Moq;

namespace GitWorktree.Api.Tests.Controllers;

public class WeatherForecastControllerTests
{
    private readonly Mock<ILogger<WeatherForecastController>> _loggerMock;
    private readonly WeatherForecastController _controller;

    public WeatherForecastControllerTests()
    {
        _loggerMock = new Mock<ILogger<WeatherForecastController>>();
        _controller = new WeatherForecastController(_loggerMock.Object);
    }

    [Fact]
    public void Get_ShouldReturnFiveWeatherForecasts()
    {
        // Act
        var result = _controller.Get();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(5);
    }

    [Fact]
    public void Get_ShouldReturnForecastsWithFutureDates()
    {
        // Arrange
        var today = DateOnly.FromDateTime(DateTime.Now);

        // Act
        var result = _controller.Get().ToList();

        // Assert
        result.Should().AllSatisfy(forecast =>
        {
            forecast.Date.Should().BeAfter(today);
        });
    }

    [Fact]
    public void Get_ShouldReturnForecastsWithDatesInSequence()
    {
        // Arrange
        var expectedStartDate = DateOnly.FromDateTime(DateTime.Now.AddDays(1));

        // Act
        var result = _controller.Get().ToList();

        // Assert
        for (int i = 0; i < result.Count; i++)
        {
            result[i].Date.Should().Be(expectedStartDate.AddDays(i));
        }
    }

    [Fact]
    public void Get_ShouldReturnForecastsWithValidTemperatureRange()
    {
        // Act
        var result = _controller.Get();

        // Assert
        result.Should().AllSatisfy(forecast =>
        {
            forecast.TemperatureC.Should().BeInRange(-20, 54);
        });
    }

    [Fact]
    public void Get_ShouldReturnForecastsWithValidSummaries()
    {
        // Arrange
        var validSummaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild",
            "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        // Act
        var result = _controller.Get();

        // Assert
        result.Should().AllSatisfy(forecast =>
        {
            forecast.Summary.Should().BeOneOf(validSummaries);
        });
    }

    [Fact]
    public void Get_ShouldReturnForecastsWithNonNullSummaries()
    {
        // Act
        var result = _controller.Get();

        // Assert
        result.Should().AllSatisfy(forecast =>
        {
            forecast.Summary.Should().NotBeNullOrEmpty();
        });
    }

    [Fact]
    public void Get_ShouldReturnDifferentResultsOnMultipleCalls()
    {
        // Act
        var result1 = _controller.Get().ToList();
        var result2 = _controller.Get().ToList();

        // Assert - Due to randomization, at least one forecast should be different
        // We compare the entire collection to see if they're not identical
        bool areIdentical = result1.SequenceEqual(result2);
        areIdentical.Should().BeFalse("because random summaries and temperatures should produce different results");
    }

    [Fact]
    public void Get_ShouldReturnEnumerableOfWeatherForecast()
    {
        // Act
        var result = _controller.Get();

        // Assert
        result.Should().BeAssignableTo<IEnumerable<WeatherForecast>>();
    }

    [Fact]
    public void WeatherForecast_TemperatureF_ShouldBeCalculatedCorrectly()
    {
        // Arrange
        var forecast = new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now),
            0,
            "Cool"
        );

        // Act
        var temperatureF = forecast.TemperatureF;

        // Assert
        temperatureF.Should().Be(32, "because 0°C equals 32°F");
    }

    [Theory]
    [InlineData(0, 32)]
    [InlineData(10, 50)]
    [InlineData(20, 68)]
    [InlineData(-20, -4)]
    [InlineData(100, 212)]
    public void WeatherForecast_TemperatureF_ShouldConvertCelsiusToFahrenheitCorrectly(
        int celsius,
        int expectedFahrenheit)
    {
        // Arrange
        var forecast = new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now),
            celsius,
            "Test"
        );

        // Act
        var actualFahrenheit = forecast.TemperatureF;

        // Assert
        actualFahrenheit.Should().Be(expectedFahrenheit);
    }

    [Fact]
    public void Constructor_ShouldAcceptLogger()
    {
        // Act & Assert
        var action = () => new WeatherForecastController(_loggerMock.Object);
        action.Should().NotThrow();
    }

    [Fact]
    public void Get_ShouldNotThrowException()
    {
        // Act & Assert
        var action = () => _controller.Get();
        action.Should().NotThrow();
    }

    [Fact]
    public void WeatherForecast_ShouldBeRecord()
    {
        // Assert
        typeof(WeatherForecast).Should().Match(t =>
            t.IsClass &&
            t.GetMethod("<Clone>$", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance) != null,
            "because WeatherForecast should be a record type");
    }

    [Fact]
    public void WeatherForecast_ShouldHaveCorrectProperties()
    {
        // Arrange
        var date = DateOnly.FromDateTime(DateTime.Now);
        var temperature = 25;
        var summary = "Warm";

        // Act
        var forecast = new WeatherForecast(date, temperature, summary);

        // Assert
        forecast.Date.Should().Be(date);
        forecast.TemperatureC.Should().Be(temperature);
        forecast.Summary.Should().Be(summary);
    }

    [Fact]
    public void WeatherForecast_WithSameValues_ShouldBeEqual()
    {
        // Arrange
        var date = DateOnly.FromDateTime(DateTime.Now);
        var forecast1 = new WeatherForecast(date, 20, "Warm");
        var forecast2 = new WeatherForecast(date, 20, "Warm");

        // Assert
        forecast1.Should().Be(forecast2);
    }

    [Fact]
    public void WeatherForecast_WithDifferentValues_ShouldNotBeEqual()
    {
        // Arrange
        var date = DateOnly.FromDateTime(DateTime.Now);
        var forecast1 = new WeatherForecast(date, 20, "Warm");
        var forecast2 = new WeatherForecast(date, 25, "Hot");

        // Assert
        forecast1.Should().NotBe(forecast2);
    }
}
