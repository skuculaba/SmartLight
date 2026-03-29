namespace SmartLight.Client.Services
{
    public interface ILightControlService
    {
        Task<int> GetBrightnessAsync();
        Task<bool> SetBrightnessAsync(int brightness);
        Task<bool> TurnOnAsync();
        Task<bool> TurnOffAsync();
    }
}
