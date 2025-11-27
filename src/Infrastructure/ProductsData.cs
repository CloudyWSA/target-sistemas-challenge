using System.Collections.Generic;
using System.Text.Json.Serialization;
using DesafioTarget.Domain;

namespace DesafioTarget.Infrastructure
{
    public class ProductsData
    {
        [JsonPropertyName("estoque")]
        public List<Product> Products { get; set; } = null!;
    }
}
