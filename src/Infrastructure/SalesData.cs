using System.Collections.Generic;
using System.Text.Json.Serialization;
using DesafioTarget.Domain;

namespace DesafioTarget.Infrastructure
{
    public class SalesData
    {
        [JsonPropertyName("vendas")]
        public List<Sale> Sales { get; set; } = null!;
    }
}
