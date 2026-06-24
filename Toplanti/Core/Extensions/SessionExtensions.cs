using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace Core.Extensions
{
    public static class SessionExtensions
    {
        public static void SetObject(this ISession session, string key, object value)
        {
            var jsonSettings = new JsonSerializerSettings();
            string objectString = JsonConvert.SerializeObject(value,jsonSettings);
            session.SetString(key, objectString);
        }

        public static T GetObject<T>(this ISession session, string key)
            where T : class
        {
            string objectString = session.GetString(key);
            return string.IsNullOrEmpty(objectString) ? null : JsonConvert.DeserializeObject<T>(objectString);
        }
    }
}
