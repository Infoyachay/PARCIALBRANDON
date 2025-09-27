using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace pc2brandon.Extensions
{
    public static class SessionExtensions
    {
        public static void Set<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        public static T? Get<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default(T) : JsonSerializer.Deserialize<T>(value);
        }
    }

    public static class SessionKeys
    {
        public const string FiltrosCatalogo = "FiltrosCatalogo";
        public const string UltimoInmuebleVisitado = "UltimoInmuebleVisitado";
    }

    public class UltimoInmuebleVisitado
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public DateTime FechaVisita { get; set; }
    }
}