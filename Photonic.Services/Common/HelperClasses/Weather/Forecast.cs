using Newtonsoft.Json;

namespace Photonic.Services.Common.HelperClasses.Weather
{
    public class Forecast
    {
        [JsonProperty("forecastday")]
        public IEnumerable<ForecastDay>? ForecastDays { get; set; }
    }
}
