using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Core.Extensions
{
    public static class HttpContextAccesorExtensions
    {
        public static void SetSession(this IHttpContextAccessor httpContextAccessor, string key, object value)
        {
            httpContextAccessor.HttpContext.Session.SetObject(key,value);
        }

        public static T GetSession<T>(this IHttpContextAccessor httpContextAccessor, string key)
            where T : class
        {
            return httpContextAccessor.HttpContext.Session.GetObject<T>(key);
        }
        public static void SetSession(this ActionContext httpContextAccessor, string key, object value)
        {
            httpContextAccessor.HttpContext.Session.SetObject(key,value);
        }

        public static T GetSession<T>(this ActionContext httpContextAccessor, string key)
            where T : class
        {
            return httpContextAccessor.HttpContext.Session.GetObject<T>(key);
        }
        public static void SetSession(this HttpContext httpContext, string key, object value)
        {
            httpContext.Session.SetObject(key,value);
        }

        public static T GetSession<T>(this HttpContext httpContext, string key)
            where T : class
        {
            return httpContext.Session.GetObject<T>(key);
        }
    }
}
