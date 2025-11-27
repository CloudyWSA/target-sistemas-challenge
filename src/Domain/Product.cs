using System;
using System.Text.Json.Serialization;

namespace DesafioTarget.Domain
{
    public class Product
    {
        [JsonPropertyName("codigoProduto")]
        public int Id { get; set; }

        [JsonPropertyName("descricaoProduto")]
        public string Description { get; set; } = null!;

        [JsonPropertyName("estoque")]
        public int StockQuantity { get; set; }
    }
}
