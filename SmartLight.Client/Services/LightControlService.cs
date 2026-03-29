using Microsoft.Extensions.Options;
using SmartLight.Client.Configuration;
using SmartLight.Client.Responses;
using System.Net.Http.Json;

namespace SmartLight.Client.Services
{
    public class LightControlService(HttpClient httpClient, IOptions<LightSystemConfig> options ) : ILightControlService
    {
        private readonly HttpClient _httpClient = httpClient;
        private readonly LightSystemConfig _config = options.Value;

        public async Task<int> GetBrightnessAsync()
        {
            try
            {
                var url = $"{_config.BaseAddress}{_config.Endpoints.GetBrightness}";

                using var timeOutCts = new CancellationTokenSource(TimeSpan.FromSeconds(_config.RequestTimeout));
                var response = await _httpClient.GetFromJsonAsync<BrightnessResponse>(url, timeOutCts.Token);

                return response?.Brightness ?? 0;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public async Task<bool> SetBrightnessAsync(int brightness)
        {
            try
            {
                var url = $"{_config.BaseAddress}{_config.Endpoints.SetBrightness}?value={brightness}";

                using var timeOutCts = new CancellationTokenSource(TimeSpan.FromSeconds(_config.RequestTimeout));
                var response = await _httpClient.GetAsync(url, timeOutCts.Token);

                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> TurnOffAsync()
        {
            return await SetBrightnessAsync(_config.MinBrightness);
        }

        public async Task<bool> TurnOnAsync()
        {
            return await SetBrightnessAsync(_config.MaxBrightness);
        }
    }
}
