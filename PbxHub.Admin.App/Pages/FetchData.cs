using PbxHub.Common;
using System;
using System.Threading.Tasks;

namespace PbxHub.Admin.App.Pages
{
    public partial class FetchData
    {
        private WeatherForecast[] forecasts;

        protected override async Task OnInitializedAsync()
        {
            forecasts = await ForecastService.GetForecastAsync(DateTime.Now);
        }
    }
}
