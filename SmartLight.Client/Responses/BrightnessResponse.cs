using System.Text.Json.Serialization;

namespace SmartLight.Client.Responses
{
    public class BrightnessResponse
    {
        [JsonPropertyName("brightness")]
        public int Brightness { get; set; }
    }
}
