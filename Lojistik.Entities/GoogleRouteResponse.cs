using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Lojistik.Entities
{
    public class GoogleRouteResponse
    {
        [JsonPropertyName("routes")]
        public List<Route> Routes { get; set; }
        public string Status { get; set; }
    }

    public class Route
    {
        [JsonPropertyName("legs")]
        public List<Leg> Legs { get; set; }
        
        [JsonPropertyName("summary")]
        public string Summary { get; set; }
    }

    public class Leg
    {
        [JsonPropertyName("distance")]
        public TextValue Distance { get; set; }

        [JsonPropertyName("duration")]
        public TextValue Duration { get; set; }

        [JsonPropertyName("duration_in_traffic")]
        public TextValue DurationInTraffic { get; set; }

        [JsonPropertyName("start_address")]
        public string StartAddress { get; set; }

        [JsonPropertyName("end_address")]
        public string EndAddress { get; set; }
    }

    public class TextValue
    {
        [JsonPropertyName("text")]
        public string Text { get; set; }

        [JsonPropertyName("value")]
        public int Value { get; set; }
    }
}
