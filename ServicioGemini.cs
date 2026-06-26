using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CarStudio
{
    public class ServicioGemini
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        public async Task<string> GenerarAnalisisLogsAsync(string apiKey, string datosCsv)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new ArgumentException("La clave API de Gemini no está configurada.");

            string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

            var promptBuilder = new StringBuilder();
            promptBuilder.AppendLine("Actúa como un experto mecánico automotriz especializado en diagnóstico de escape, inyección y control de emisiones.");
            promptBuilder.AppendLine("A continuación, te proporciono los datos de lecturas de OBD-II capturados durante un recorrido en formato CSV.");
            promptBuilder.AppendLine("Por favor, analiza detalladamente el comportamiento del vehículo enfocado en:");
            promptBuilder.AppendLine("1. Eficiencia y salud del Catalizador (analizando y comparando S. Oxígeno Pre-Cat S1 y Post-Cat S2, y la temperatura del Catalizador si está disponible). Explica claramente la oscilación del sensor pre y post catalizador.");
            promptBuilder.AppendLine("2. Ajustes de combustible a corto (STFT) y largo plazo (LTFT) indicando si la mezcla está equilibrada o si hay fugas de vacío.");
            promptBuilder.AppendLine("3. Relación de RPM, velocidad y temperatura del motor para verificar el termostato y comportamiento general.");
            promptBuilder.AppendLine("4. Conclusión diagnóstica de la salud del catalizador y recomendaciones de servicio claras.");
            promptBuilder.AppendLine();
            promptBuilder.AppendLine("Datos del log CSV:");
            promptBuilder.AppendLine(datosCsv);

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = promptBuilder.ToString() }
                        }
                    }
                }
            };

            string jsonRequest = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            string jsonResponse = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Error de Gemini (Código {response.StatusCode}): {jsonResponse}");
            }

            using (JsonDocument doc = JsonDocument.Parse(jsonResponse))
            {
                var root = doc.RootElement;
                if (root.TryGetProperty("candidates", out var candidates) &&
                    candidates.GetArrayLength() > 0 &&
                    candidates[0].TryGetProperty("content", out var contentProp) &&
                    contentProp.TryGetProperty("parts", out var parts) &&
                    parts.GetArrayLength() > 0 &&
                    parts[0].TryGetProperty("text", out var text))
                {
                    return text.GetString() ?? "No se recibió respuesta del modelo.";
                }
            }

            return "Error al procesar la respuesta JSON de Gemini.";
        }
    }
}
