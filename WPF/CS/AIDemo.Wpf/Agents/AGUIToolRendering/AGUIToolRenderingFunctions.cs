using System;
using System.ComponentModel;
using System.Threading.Tasks;
using AIDemo.Models;
using AIDemo.Services.AGUIToolRendering;
using Microsoft.Extensions.AI;

namespace AIDemo.Agents.AGUIToolRendering {
    public class AGUIToolRenderingFunctions {
        readonly AGUIToolRenderingWeatherService weatherService;

        public AGUIToolRenderingFunctions(AGUIToolRenderingWeatherService weatherService) {
            this.weatherService = weatherService;
        }

        public AIFunction GetWeatherTool()
            => AIFunctionFactory.Create((Func<string, Task<WeatherWidgetData>>)GetWeatherAsync, "GetWeather",
                "Returns the current weather and 5-day forecast for a specified city as JSON.");

        [Description("Gets current weather and 5-day forecast for a specified city. Returns a beautifully formatted weather widget with temperature, humidity, wind speed, and daily forecasts.")]
        
        async Task<WeatherWidgetData> GetWeatherAsync(
            [Description("The name of the city to get weather for (e.g., 'London', 'New York', 'Tokyo')")] string cityName) {
            return await weatherService.GetWeatherAsync(cityName).ConfigureAwait(false);
        }
    }
}
