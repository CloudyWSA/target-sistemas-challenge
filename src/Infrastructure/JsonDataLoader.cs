using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace DesafioTarget.Infrastructure
{
    public static class JsonDataLoader
    {
        public static T LoadData<T>(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"File not found: {filePath}");
            }

            string json = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<T>(json, options)!;
        }
    }
}
