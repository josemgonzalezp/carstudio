using System;
using System.IO;
using System.Text.Json;

namespace CarStudio
{
    // Clases de mapeo (Modelo de datos)
    public class RootConfig
    {
        public ConfiguracionSeccion Configuracion { get; set; } = new ConfiguracionSeccion();
    }

    public class ConfiguracionSeccion
    {
        public string? PuertoCom { get; set; }
        public string? BaudRate { get; set; }
        public string? GeminiApiKey { get; set; }
    }

    // Clase encargada de la lógica (Gestor)
    public class GestorConfiguracion
    {
        private readonly string _rutaArchivo = "appsettings.json";

        public void Guardar(string puerto, string baudrate, string? apiKey = null)
        {
            var configData = Cargar() ?? new RootConfig();
            if (configData.Configuracion == null)
            {
                configData.Configuracion = new ConfiguracionSeccion();
            }

            configData.Configuracion.PuertoCom = puerto;
            configData.Configuracion.BaudRate = baudrate;
            
            if (apiKey != null)
            {
                configData.Configuracion.GeminiApiKey = apiKey;
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(configData, options);

            File.WriteAllText(_rutaArchivo, jsonString);
        }

        public void GuardarApiKey(string apiKey)
        {
            var configData = Cargar() ?? new RootConfig();
            if (configData.Configuracion == null)
            {
                configData.Configuracion = new ConfiguracionSeccion();
            }

            configData.Configuracion.GeminiApiKey = apiKey;

            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(configData, options);

            File.WriteAllText(_rutaArchivo, jsonString);
        }

        public RootConfig? Cargar()
        {
            if (!File.Exists(_rutaArchivo)) return null;

            try
            {
                string jsonString = File.ReadAllText(_rutaArchivo);
                return JsonSerializer.Deserialize<RootConfig>(jsonString);
            }
            catch (Exception)
            {
                // Si el archivo está corrupto o vacío
                return null;
            }
        }
    }
}