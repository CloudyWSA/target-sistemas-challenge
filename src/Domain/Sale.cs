using System;
using System.Text.Json.Serialization;

namespace DesafioTarget.Domain
{
    public class Sale
    {
        [JsonPropertyName("vendedor")]
        public string Seller { get; set; } = null!;

        [JsonPropertyName("valor")]
        public decimal Value { get; set; }
    }
}
