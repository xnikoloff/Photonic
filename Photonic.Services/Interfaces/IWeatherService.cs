using Photonic.Services.Common.HelperClasses.Weather;

namespace Photonic.Services.Interfaces
{
    public interface IWeatherService
    {
        Task<WeatherForecast> GetForecast(string settlementId);
        Task<WeatherForecast> GetForecastForPlace(Guid placeId);
        Task<WeatherCurrent> GetCurrentWeather(string settlement);
    }
}
