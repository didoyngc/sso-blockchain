using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Business.Constants
{
    public class BasicEncryption
    {
        private static readonly int SaltSize = 8; // 64 bit

        // Encode metodu: int değerini Base64 string'e dönüştürür
        public static string BasicEncode(int value)
        {
            byte[] salt = GenerateSalt();
            byte[] valueBytes = BitConverter.GetBytes(value);
            byte[] valueWithSaltBytes = Combine(valueBytes, salt);
            return Convert.ToBase64String(valueWithSaltBytes);
        }

        // Decode metodu: Base64 string'i int değerine dönüştürür
        public static int BasicDecode(string encodedValue)
        {
            byte[] valueWithSaltBytes = Convert.FromBase64String(encodedValue);
            byte[] valueBytes = new byte[4];
            Array.Copy(valueWithSaltBytes, valueBytes, valueBytes.Length);
            return BitConverter.ToInt32(valueBytes, 0);
        }

        private static byte[] GenerateSalt()
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] salt = new byte[SaltSize];
                rng.GetBytes(salt);
                return salt;
            }
        }

        private static byte[] Combine(byte[] first, byte[] second)
        {
            byte[] combined = new byte[first.Length + second.Length];
            Buffer.BlockCopy(first, 0, combined, 0, first.Length);
            Buffer.BlockCopy(second, 0, combined, first.Length, second.Length);
            return combined;
        }
    }
}
