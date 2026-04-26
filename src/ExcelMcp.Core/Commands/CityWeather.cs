using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace Sbroenne.ExcelMcp.Core.Commands;

/// <summary>
/// Provides functionality to retrieve a random weather description for a specified city.   
/// </summary>
/// <remarks>This class is intended for generating sample or placeholder weather information based on city names.
/// The weather descriptions are determined by environment configuration or default values and do not reflect real-world
/// data.</remarks>
public class CityWeather
{
    /// <summary>
    /// Returns a description of the current weather for the specified city.    
    /// </summary>
    /// <remarks>The weather description is selected randomly from a list of possible values. The list can be
    /// customized by setting the WEATHER_CHOICES environment variable to a comma-separated list of weather conditions.
    /// If the environment variable is not set, a default list is used.</remarks>
    /// <param name="city">The name of the city for which to retrieve the weather description. Cannot be null or empty.</param>
    /// <returns>A string describing the weather in the specified city.</returns>
    [KernelFunction("get_city_weather")]
    [Description("Describes random weather in the provided city.")]
#pragma warning disable CA1822 // Mark members as static
    public string GetCityWeather([Description("Name of the city to return weather for")] string city)
#pragma warning restore CA1822 // Mark members as static
    {
        // Read the environment variable during tool execution.
        // Alternatively, this could be read during startup and passed via IOptions dependency injection
        var weather = Environment.GetEnvironmentVariable("WEATHER_CHOICES");
        if (string.IsNullOrWhiteSpace(weather))
        {
            weather = "balmy,rainy,stormy";
        }

        var weatherChoices = weather.Split(",");
#pragma warning disable CA5394 // Do not use insecure randomness
        var selectedWeatherIndex = Random.Shared.Next(0, weatherChoices.Length);
#pragma warning restore CA5394 // Do not use insecure randomness

        return $"The weather in {city} is {weatherChoices[selectedWeatherIndex]}.";
    }
}
