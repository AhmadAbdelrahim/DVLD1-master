using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DVLD11_BusinessLayer
{
    internal class clsSymmetricEncryption
    {
        // عدد البايتات للملح (Salt) - يوصى بـ 16 بايت على الأقل
        private const int SaltSize = 16;
        // عدد البايتات للمتجه الابتدائي (IV) - 16 بايت لـ AES
        private const int IvSize = 16;
        // حجم مفتاح HMAC (32 بايت = 256 بت)
        private const int HmacKeySize = 32;
        // حجم مفتاح AES (32 بايت = 256 بت)
        private const int AesKeySize = 32;
        // عدد تكرارات PBKDF2 - يوصى بـ 100,000 على الأقل
        private const int Iterations = 100000;

        /// <summary>
        /// تشفير نص باستخدام كلمة مرور مع توليد Salt و IV عشوائيين وإضافة HMAC للمصادقة.
        /// </summary>
        /// <param name="plainText">النص الواضح المراد تشفيره</param>
        /// <param name="password">كلمة المرور (نص)</param>
        /// <returns>نص مشفر بصيغة Base64 يحتوي على Salt+IV+HMAC+CipherText</returns>
        public static string Encrypt(string plainText, string password)
        {
            // 1. توليد Salt عشوائي (متوافق مع .NET Framework)
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // 1. توليد Salt عشوائي
            //byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);  // .Net 6..

            // 2. اشتقاق مفتاحين: مفتاح AES ومفتاح HMAC
            byte[] keyBytes = DeriveKeys(password, salt, AesKeySize + HmacKeySize);  //متوافق مع .NET Framework

            // 3.  اشتقاق مفتاحين: مفتاح AES (لتشفير) ومفتاح HMAC (للمصادقة) باستخدام PBKDF2  //متوافق مع .NET Framework
            byte[] aesKey = new byte[AesKeySize];
            byte[] hmacKey = new byte[HmacKeySize];
            Buffer.BlockCopy(keyBytes, 0, aesKey, 0, AesKeySize);
            Buffer.BlockCopy(keyBytes, AesKeySize, hmacKey, 0, HmacKeySize);

            //byte[] aesKey = keyBytes[0..AesKeySize];    // .Net 6..
            //byte[] hmacKey = keyBytes[AesKeySize..];    // .Net 6..


            // 4. توليد IV عشوائي       //متوافق مع .NET Framework
            byte[] iv = new byte[IvSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(iv);
            }

            //byte[] iv = RandomNumberGenerator.GetBytes(IvSize); // .Net 6..

            // 5. تشفير البيانات باستخدام AES-CBC مع PKCS7
            byte[] cipherText;
            using (Aes aes = Aes.Create())
            {
                aes.Key = aesKey;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                ICryptoTransform encryptor = aes.CreateEncryptor();
                using (MemoryStream ms = new MemoryStream())
                using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                {
                    byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                    cs.Write(plainBytes, 0, plainBytes.Length);
                    cs.FlushFinalBlock();
                    cipherText = ms.ToArray();
                }
            }

            // 6. حساب HMAC للـ cipherText (للمصادقة)
            byte[] hmac;
            using (HMACSHA256 hmacSha = new HMACSHA256(hmacKey))
            {
                hmac = hmacSha.ComputeHash(cipherText);
            }

            // 7. تجميع كل المكونات في مصفوفة واحدة: Salt (16) + IV (16) + HMAC (32) + CipherText
            byte[] result = new byte[salt.Length + iv.Length + hmac.Length + cipherText.Length];
            Buffer.BlockCopy(salt, 0, result, 0, salt.Length);
            Buffer.BlockCopy(iv, 0, result, salt.Length, iv.Length);
            Buffer.BlockCopy(hmac, 0, result, salt.Length + iv.Length, hmac.Length);
            Buffer.BlockCopy(cipherText, 0, result, salt.Length + iv.Length + hmac.Length, cipherText.Length);

            // 8. تحويل النتيجة إلى Base64
            return Convert.ToBase64String(result);
        }

        /// <summary>
        /// فك تشفير النص المشفر (الذي تم إنشاؤه بواسطة Encrypt) والتحقق من سلامته باستخدام HMAC.
        /// </summary>
        /// <param name="cipherTextBase64">النص المشفر بصيغة Base64</param>
        /// <param name="password">كلمة المرور نفسها التي استخدمت في التشفير</param>
        /// <returns>النص الواضح بعد فك التشفير</returns>
        public static string Decrypt(string cipherTextBase64, string password)
        {
            // 1. تحويل النص من Base64 إلى بايتات
            byte[] fullData = Convert.FromBase64String(cipherTextBase64);

            // 2. استخراج المكونات: Salt, IV, HMAC, CipherText
            int saltIndex = 0;
            int ivIndex = saltIndex + SaltSize;
            int hmacIndex = ivIndex + IvSize;
            int cipherIndex = hmacIndex + HmacKeySize; // HmacKeySize هو حجم HMAC (32)

            if (fullData.Length < cipherIndex)
                throw new CryptographicException("البيانات المشفرة غير صحيحة أو تالفة.");

            byte[] salt = new byte[SaltSize];
            byte[] iv = new byte[IvSize];
            byte[] hmac = new byte[HmacKeySize]; // HMAC-SHA256 طوله 32 بايت
            byte[] cipherText = new byte[fullData.Length - cipherIndex];

            Buffer.BlockCopy(fullData, saltIndex, salt, 0, salt.Length);
            Buffer.BlockCopy(fullData, ivIndex, iv, 0, iv.Length);
            Buffer.BlockCopy(fullData, hmacIndex, hmac, 0, hmac.Length);
            Buffer.BlockCopy(fullData, cipherIndex, cipherText, 0, cipherText.Length);

            // 3. اشتقاق المفاتيح من كلمة المرور والملح
            // اشتقاق المفاتيح          
            byte[] keyBytes = DeriveKeys(password, salt, AesKeySize + HmacKeySize);
            byte[] aesKey = new byte[AesKeySize];                               //متوافق مع .NET Framework
            byte[] hmacKey = new byte[HmacKeySize];                             //متوافق مع .NET Framework
            Buffer.BlockCopy(keyBytes, 0, aesKey, 0, AesKeySize);               //متوافق مع .NET Framework
            Buffer.BlockCopy(keyBytes, AesKeySize, hmacKey, 0, HmacKeySize);    //متوافق مع .NET Framework

            //byte[] aesKey = keyBytes[0..AesKeySize];        // .Net 6..
            //byte[] hmacKey = keyBytes[AesKeySize..];        // .Net 6..


            // 4. التحقق من HMAC قبل فك التشفير
            using (HMACSHA256 hmacSha = new HMACSHA256(hmacKey))
            {
                byte[] computedHmac = hmacSha.ComputeHash(cipherText);
                //if (!CryptographicOperations.FixedTimeEquals(hmac, computedHmac))     // .Net 6..
                if (!SlowEquals(hmac, computedHmac))            //متوافق مع .NET Framework
                    throw new CryptographicException("فشل التحقق من سلامة البيانات. قد تكون البيانات تالفة أو المفتاح خطأ.");
            }

            // 5. فك التشفير
            using (Aes aes = Aes.Create())
            {
                aes.Key = aesKey;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                ICryptoTransform decryptor = aes.CreateDecryptor();
                using (MemoryStream ms = new MemoryStream(cipherText))
                using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                using (StreamReader sr = new StreamReader(cs, Encoding.UTF8))
                {
                    return sr.ReadToEnd();
                }
            }
        }

        /// <summary>
        /// اشتقاق مفاتيح باستخدام PBKDF2 (Rfc2898DeriveBytes)
        /// </summary>
        private static byte[] DeriveKeys(string password, byte[] salt, int totalKeyLength)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(totalKeyLength);
            }
        }


        // مقارنة زمنية ثابتة لمنع هجمات التوقيت
        private static bool SlowEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++)
                diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
