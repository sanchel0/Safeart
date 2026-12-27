using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Hosting;
using Newtonsoft.Json;

namespace Services
{
    public static class TranslationService
    {
        /*private static Dictionary<string, string> _cachedTranslations = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private static string _loadedLanguage = string.Empty;

        /// <summary>
        /// Traduce una clave utilizando el idioma actual provisto por LanguageManager.
        /// </summary>
        public static string Translate(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return key;

            string currentLanguage = LanguageManager.Instance.GetCurrentLanguage();

            // Si cambió el idioma o la caché está vacía, recargamos el archivo JSON
            if (_loadedLanguage != currentLanguage || _cachedTranslations.Count == 0)
            {
                LoadTranslations(currentLanguage);
            }

            // Si encuentra la clave devuelve la traducción, sino devuelve la misma clave como fallback
            return _cachedTranslations.TryGetValue(key, out var translated) ? translated : key;
        }

        private static void LoadTranslations(string language)
        {
            try
            {
                string jsonFilePath = string.Empty;

                // Obtiene la ruta física compatible con ASP.NET Web Forms sin depender de HttpContext
                if (HostingEnvironment.IsHosted)
                {
                    jsonFilePath = HostingEnvironment.MapPath($"~/App_Data/Languages/{language}.json");
                }
                else
                {
                    jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "Languages", $"{language}.json");
                }

                if (File.Exists(jsonFilePath))
                {
                    string jsonContent = File.ReadAllText(jsonFilePath);
                    var dict = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonContent);

                    _cachedTranslations = dict != null
                        ? new Dictionary<string, string>(dict, StringComparer.OrdinalIgnoreCase)
                        : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                    _loadedLanguage = language;
                }
                else
                {
                    _cachedTranslations = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                }
            }
            catch
            {
                // Fallback seguro ante cualquier error de lectura o parseo del JSON
                _cachedTranslations = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
        }*/

        // Caché segura por idioma (ej: "es" -> diccionario español, "en" -> diccionario inglés)
        private static readonly ConcurrentDictionary<string, Dictionary<string, string>> _translationsByLang =
            new ConcurrentDictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

        public static string Translate(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return key;

            // Obtiene el idioma aislado de la sesión del usuario actual (logueado o OfflineLanguage)
            string currentLanguage = HttpContext.Current?.Session != null
                ? SessionManager.Language.ToString()
                : LanguageManager.Instance.GetCurrentLanguage();

            // Carga el JSON de ese idioma solo si no estaba ya en caché
            var dict = _translationsByLang.GetOrAdd(currentLanguage, LoadTranslations);
            var assembly = System.Reflection.Assembly.GetExecutingAssembly();
            string[] recursos = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceNames();

            return dict.TryGetValue(key, out var translated) ? translated : key;
        }

        private static Dictionary<string, string> LoadTranslations(string language)
        {
            string langNormalized = string.IsNullOrWhiteSpace(language)
                ? "es"
                : language.Trim().ToLowerInvariant();

            try
            {
                // 1. Intentar cargar primero desde el archivo físico en App_Data/Languages
                string jsonFilePath = HostingEnvironment.IsHosted
                    ? HostingEnvironment.MapPath($"~/App_Data/Languages/{langNormalized}.json")
                    : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "Languages", $"{langNormalized}.json");

                if (!string.IsNullOrEmpty(jsonFilePath) && File.Exists(jsonFilePath))
                {
                    string jsonContent = File.ReadAllText(jsonFilePath);
                    var rawFileDict = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonContent);

                    if (rawFileDict != null)
                    {
                        return rawFileDict
                            .GroupBy(x => x.Key, StringComparer.OrdinalIgnoreCase)
                            .ToDictionary(g => g.Key, g => g.First().Value, StringComparer.OrdinalIgnoreCase);
                    }
                }

                // 2. Fallback: buscar en los recursos embebidos del assembly
                var assembly = System.Reflection.Assembly.GetExecutingAssembly();
                string resourceName = $"Services.Languages.{langNormalized}.json";

                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                {
                    if (stream != null)
                    {
                        using (StreamReader reader = new StreamReader(stream))
                        using (JsonTextReader jsonReader = new JsonTextReader(reader))
                        {
                            jsonReader.FloatParseHandling = FloatParseHandling.Double;

                            var serializer = new JsonSerializer();
                            var rawList = serializer.Deserialize<Dictionary<string, string>>(jsonReader);

                            if (rawList != null)
                            {
                                return rawList
                                    .GroupBy(x => x.Key, StringComparer.OrdinalIgnoreCase)
                                    .ToDictionary(g => g.Key, g => g.First().Value, StringComparer.OrdinalIgnoreCase);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al cargar JSON de traducciones: " + ex.Message);
            }

            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }
    }
}
