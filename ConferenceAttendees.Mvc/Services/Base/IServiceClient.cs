using ConferenceAttendees.Mvc.Services.Base.Api;
using ConferenceAttendees.Mvc.Services.Base.WeatherForecast;

namespace ConferenceAttendees.Mvc.Services.Base
{
    public interface IServiceClient
    {
        ApiRequestBuilder Api { get; }
        WeatherForecastRequestBuilder WeatherForecast { get; }
    }
}