using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;
using Castle.Core.Internal;
using Castle.DynamicProxy;
using Core.Utilities.Results;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;

namespace Core.Extensions
{
    public static class StringExtensions
    {
        public static string ConvertToMicrosoftMd5(this string text)
        {
            MD5CryptoServiceProvider pwd = new MD5CryptoServiceProvider();
            var result= Hash(text, pwd);
            return "{MD5}" + result;
        }

        public static string ConvertToMd5(this string text)
        {
            MD5CryptoServiceProvider pwd = new MD5CryptoServiceProvider();
            var result= Hash(text, pwd);
            return result;
        }

        private static string Hash(string metin, HashAlgorithm alg)
        {
            byte[] valueBytes = System.Text.Encoding.UTF8.GetBytes(metin);
            byte[] hashedBytes = alg.ComputeHash(valueBytes);
            return Convert.ToBase64String(hashedBytes);
        }

        public static string ToFirstUpperRestLower(this string text, bool everyFirstChar = false)
        {
            if (text.IsNullOrEmpty()) return "";
            if (text.Length == 1) return text.First().ToString().ToUpper(new CultureInfo("tr-TR", false));
            if(everyFirstChar)
                return string.Join(" ", text.Split(' ').Select(p => p.ToFirstUpperRestLower()).ToArray());
            return $"{text.First().ToString().ToUpper(new CultureInfo("tr-TR", false))}{text.Substring(1).ToLower(new CultureInfo("tr-TR", false))}";
        }
        public static string ToFirstLetters(this string text, bool everyFirstChar = false)
        {
            if (text.IsNullOrEmpty()) return "";
            if (text.Length == 1) return text.First().ToString().ToUpper(new CultureInfo("tr-TR", false));
            if (everyFirstChar)
                return string.Join("", text.Split(' ').Select(p => p.ToFirstLetters()).ToArray());
            return $"{text.First().ToString().ToUpper(new CultureInfo("tr-TR", false))}";
        }
        public static string ToLowerTr(this string text)
        {
            return text.ToLower(new CultureInfo("tr-TR", false));
        }
    
        public static string ToStr(this object Deger)
        {
            if (Deger == null)
            {

                return "";
            }
            else
            {

                return Deger.ToString();
            }

        }
        public static SecureString ToSecureString(this string text)
        {
            var secureString = new SecureString();
            text.ToCharArray().ToList().ForEach(secureString.AppendChar);
            secureString.MakeReadOnly();
            return secureString;
        }

        public static Stream ToStream(this string text)
        {
            var stream = new MemoryStream();
            var writer = new StreamWriter(stream);
            writer.Write(text);
            writer.Flush();
            stream.Position = 0;
            return stream;
        }
        
        public static string[] Split(this string text, string splitter) 
        {
            return text.Split(new[] { splitter }, StringSplitOptions.None);
        }

        public static T ParseSoap<T>(this string text) where T : class
        {
            using (Stream stream = new MemoryStream())
            {
                byte[] data = Encoding.UTF8.GetBytes(text);
                stream.Write(data, 0, data.Length);
                stream.Position = 0;
                DataContractSerializer deserializer = new DataContractSerializer(typeof(T));

                return (T) deserializer.ReadObject(stream);
            }
        }
        public static string ToPageLink(this string deger, string page, string dil, string id)
        {
            if (deger == null)
            {
                deger = "";
            }
            else
            {
                string Temp = deger.ToLower();
                Temp = Temp.Replace("-", ""); Temp = Temp.Replace(" ", "-");
                Temp = Temp.Replace("ç", "c"); Temp = Temp.Replace("ğ", "g");
                Temp = Temp.Replace("ı", "i"); Temp = Temp.Replace("ö", "o");
                Temp = Temp.Replace("ş", "s"); Temp = Temp.Replace("ü", "u");
                Temp = Temp.Replace("\"", ""); Temp = Temp.Replace("/", "");
                Temp = Temp.Replace("(", ""); Temp = Temp.Replace(")", "");
                Temp = Temp.Replace("{", ""); Temp = Temp.Replace("}", "");
                Temp = Temp.Replace("%", ""); Temp = Temp.Replace("&", "");
                Temp = Temp.Replace("+", ""); Temp = Temp.Replace(",", "");
                Temp = Temp.Replace("?", ""); Temp = Temp.Replace(".", "_");
                Temp = Temp.Replace("ı", "i"); Temp = Temp.Replace("'", "");
                Temp = Temp.Replace(":", "-");
                deger = "/" + dil + "/" + page + "/" + Temp + "-" + id;
            }
            return deger;
        }
        public static string GetImageSourceDataFromUrl(this string url)
        {
            using (var client = new WebClient())
            {
                try
                {
                    var data = client.DownloadData(url);
                    var mimeType = client.ResponseHeaders["Content-Type"];
                    return $"data:image/png;base64,{Convert.ToBase64String(data)}";
                }
                catch { return null; }
            }
        }
        public static string ToGsmNumberFormat(this string gsmText)
        {
            if (gsmText == null) return ""; 
            var gsm = gsmText.Trim().Replace(" ", string.Empty);
            return gsm.Substring(0, 1) == "0" ? gsm.Substring(1) : gsm;
        }
        
        public static DataResponse<T> GetJsonResponseFromApi<T>(this string apiUrl) 
            where T : class, new()
        {
            try
            {
                HttpWebRequest httpWebRequest = (HttpWebRequest) WebRequest.Create(apiUrl);
                httpWebRequest.Method = WebRequestMethods.Http.Get;
                httpWebRequest.Accept = "application/json";
                HttpWebResponse httpWebResponse = (HttpWebResponse) httpWebRequest.GetResponse();
                if (httpWebResponse.StatusCode == HttpStatusCode.OK)
                {
                    using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream() ?? throw new InvalidOperationException()))
                    {
                        return JsonConvert.DeserializeObject<DataResponse<T>>(streamReader.ReadToEnd());
                    }
                }

                if (httpWebResponse.StatusCode == HttpStatusCode.InternalServerError || httpWebResponse.StatusCode == HttpStatusCode.Unauthorized)
                {
                    using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream() ?? throw new InvalidOperationException()))
                    {
                        var result = JsonConvert.DeserializeObject<ErrorDetails>(streamReader.ReadToEnd());
                        return new DataResponse<T>{ Data = default, Success = false, Message = result?.Message};
                    }
                }
            }
            catch (Exception e)
            {
                return new DataResponse<T>{ Data = default, Success = false, Message = $"MuAPI-ERR02 - Beklenmedik bir hata oluştu. Hata açıklaması: {e.Message}"};
            }
            return new DataResponse<T>{ Data = default, Success = false, Message = "MuAPI-ERR01 - Beklenmedik bir hata oluştu."};
            
        }

        public static Response GetJsonResponseFromApi(this string apiUrl)
        {
            try
            {
                HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(apiUrl);
                httpWebRequest.Method = WebRequestMethods.Http.Get;
                httpWebRequest.Accept = "application/json";
                HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                if (httpWebResponse.StatusCode == HttpStatusCode.OK)
                {
                    using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream() ?? throw new InvalidOperationException()))
                    {
                        return JsonConvert.DeserializeObject<Response>(streamReader.ReadToEnd());
                    }
                }
                if (httpWebResponse.StatusCode == HttpStatusCode.InternalServerError || httpWebResponse.StatusCode == HttpStatusCode.Unauthorized)
                {
                    using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream() ?? throw new InvalidOperationException()))
                    {
                        var result = JsonConvert.DeserializeObject<ErrorDetails>(streamReader.ReadToEnd());
                        return new Response{ Success = false, Message = result?.Message};
                    }
                }
            }
            catch (Exception e)
            {
                return new Response{ Success = false, Message = $"MuAPI-ERR02 - Beklenmedik bir hata oluştu. Hata açıklaması: {e.Message}"};
            }
            return new Response{ Success = false, Message = "MuAPI-ERR01 - Beklenmedik bir hata oluştu."};
        }

        public static string ConvertLogMessage(this string message, IInvocation invocation)
        {
            if (message == null) return invocation.GetReturnValueText();
            while (true)
            {
                var openTagIndex = message.IndexOf("$[", StringComparison.Ordinal) + 2;
                var closeTagIndex = message.IndexOf("]", StringComparison.Ordinal);
                if (openTagIndex == 1 || closeTagIndex == -1) return message;
                var variable = message.Substring(openTagIndex, closeTagIndex - openTagIndex);
                message = $"{message.Substring(0, openTagIndex - 2)}{invocation.GetArgumentValue(variable)}{message.Substring(closeTagIndex + 1)}";
            }
        }
        public static bool IsNullOrEmpty(this string text)
        {
            return string.IsNullOrEmpty(text);
        }
    }
}
