using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security.Cryptography;

namespace CommonUtility
{
    public static class AesAlgorithm
    {
        public static byte[] Key
        {
            get;
            set;
        }
        public static byte[] IV
        {
            get;
            set;
        }
        public static String Encrypt(String plainText)
        {
            if (Key == null || Key.Length == 0 || IV == null || IV.Length == 2)
                throw new Exception("Key or IV not initialized");
            else
            {
                String encrypted = String.Empty;
                using (AesManaged aesManaged = new AesManaged())
                {
                    ICryptoTransform encryptor = aesManaged.CreateEncryptor(Key, IV);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                        {
                            using (StreamWriter sw = new StreamWriter(cs))
                            {
                                sw.Write(plainText);
                            }
                            encrypted = Convert.ToBase64String(ms.ToArray());
                        }
                    }
                }
                return encrypted;
            }
        }
        public static String Decrypt(String plainText)
        {
            if (Key == null || Key.Length == 0 || IV == null || IV.Length == 2)
                throw new Exception("Key or IV not initialized");
            else
            {
                String decrypted = String.Empty;
                using (AesManaged aesManaged = new AesManaged())
                {
                    ICryptoTransform decryptor = aesManaged.CreateDecryptor(Key, IV);
                    using (MemoryStream ms = new MemoryStream(Convert.FromBase64String(plainText)))
                    {
                        using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                        {
                            using (StreamReader sr = new StreamReader(cs))
                            {
                                decrypted = sr.ReadToEnd();
                            }
                        }
                    }
                }
                return decrypted;
            }
        }
    }
}
