namespace SmartLight.Client.Configuration
{
    public class LightSystemConfig
    {
        public string BaseAddress { get; set; } = string.Empty;
        public int MinBrightness { get; set; }
        public int MaxBrightness { get; set; }
        public int RequestTimeout { get; set; }
        public EndpointsConfig Endpoints { get; set; } = new();
    }
}
