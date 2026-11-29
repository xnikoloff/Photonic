using Newtonsoft.Json;

namespace Photonic.Services.Common.HelperClasses.Weather
{
    public class ForecastDay
    {
        [JsonProperty("day")]
        public Day? Day { get; set; }
    }
}
