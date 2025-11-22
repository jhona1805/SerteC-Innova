using Microsoft.Extensions.Configuration;
using SistemaVenta.BLL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SistemaVenta.BLL.Implementacion
{
    public class GeminiService : IGeminiService
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;

        public GeminiService(IConfiguration configuration)
        {
            _apiKey = configuration["GeminiSettings:ApiKey"];
            _httpClient = new HttpClient();
        }

        public async Task<string> GenerarRespuestaAsync(string prompt)
        {
            try
            {
                // ✅ MODELO CORREGIDO
                var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={_apiKey}";

                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = prompt }
                            }
                        }
                    }
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(url, content);
                var responseString = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    using var doc = JsonDocument.Parse(responseString);
                    var text = doc.RootElement
                        .GetProperty("candidates")[0]
                        .GetProperty("content")
                        .GetProperty("parts")[0]
                        .GetProperty("text")
                        .GetString();

                    return text ?? "No se pudo generar respuesta";
                }
                else
                {
                    return $"Error de API: {responseString}";
                }
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        public async Task<string> AnalizarVentasAsync(string datosVentas)
        {
            var prompt = $@"Eres un asistente experto en análisis de ventas para SERTEC INNOVA. 
Analiza los siguientes datos y proporciona:

1. Resumen Ejecutivo: Análisis general del desempeño
2. Tendencias Identificadas: Patrones y comportamientos
3. Recomendaciones: Acciones concretas para mejorar

Datos de Ventas:
{datosVentas}

Responde en español de forma profesional y concisa.";

            return await GenerarRespuestaAsync(prompt);
        }

        public async Task<string> GenerarDescripcionProductoAsync(string nombreProducto, string caracteristicas)
        {
            var prompt = $@"Genera una descripción de producto atractiva para SERTEC INNOVA:

Producto: {nombreProducto}
Características: {caracteristicas}

La descripción debe ser persuasiva, profesional y máximo 100 palabras. En español.";

            return await GenerarRespuestaAsync(prompt);
        }

        public async Task<string> SugerirProductosAsync(string categoriaActual)
        {
            var prompt = $@"Sugiere 5 productos complementarios para la categoría: {categoriaActual}

Para cada producto indica:
- Nombre
- Por qué complementa
- Beneficio para el cliente

Responde en español, formato lista.";

            return await GenerarRespuestaAsync(prompt);
        }
    }
}