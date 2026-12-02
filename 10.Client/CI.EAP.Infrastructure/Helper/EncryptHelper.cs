using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CI.EAP.Infrastructure
{
    public static class EncryptHelper
    {
        public static string XOREncrypt(string content, string secretKey)
        {
            char[] data = content.ToCharArray();
            char[] key = secretKey.ToCharArray();
            for (int i = 0; i < data.Length; i++)
            {
                data[i] ^= key[i % key.Length];
            }
            string encryptStr = new string(data); 
            return encryptStr;
        }

        public static string XORDecrypt(char[] data, string secretKey)
        {
            char[] key = secretKey.ToCharArray();

            for (int i = 0; i < data.Length; i++)
            {
                data[i] ^= key[i % key.Length];
            }

            return new string(data);
        }
    }
}
