using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;
using SmartLight.Client.Configuration;
using SmartLight.Client.Services;

namespace SmartLight.Client.Pages
{
    public partial class Home(ILightControlService lightService, IOptions<LightSystemConfig> options) : ComponentBase
    {
        private readonly ILightControlService _lightService = lightService;
        private readonly IOptions<LightSystemConfig> _options = options;

        private int Brightness { get; set; } = 0;
        private string StatusMessage = "Очікування команд...";
        private const string ErrorMessage = "Помилка з'єднання з контролером!";

        protected override async Task OnInitializedAsync()
        {
            Brightness = await _lightService.GetBrightnessAsync();
        }

        private async Task SendPwmRequest()
        {
            await HandleAction(
                () => _lightService.SetBrightnessAsync(Brightness),
                "Успішно застосовано!",
                onFail: async () =>
                {
                    Brightness = await _lightService.GetBrightnessAsync();
                });
        }

        private async Task TurnOff()
        {
            await HandleAction(
                _lightService.TurnOffAsync,
                "Вимкнено!",
                onSuccess: () =>
                {
                    Brightness = _options.Value.MinBrightness;
                    return Task.CompletedTask;
                });
        }

        private async Task TurnOn()
        {
            await HandleAction(
                _lightService.TurnOnAsync,
                "Увімкнено на максимум!",
                onSuccess: () =>
                {
                    Brightness = _options.Value.MaxBrightness;
                    return Task.CompletedTask;
                });
        }

        private async Task HandleAction(Func<Task<bool>> action, string successMessage, Func<Task>? onSuccess = null, Func<Task>? onFail = null)
        {
            SetSendingStatus();

            var success = await action();

            StatusMessage = success ? successMessage : ErrorMessage;

            if (success && onSuccess != null)
                await onSuccess();

            if (!success && onFail != null)
                await onFail();
        }

        private void SetSendingStatus()
        {
            StatusMessage = "Відправка запиту...";
        }
    }
}
