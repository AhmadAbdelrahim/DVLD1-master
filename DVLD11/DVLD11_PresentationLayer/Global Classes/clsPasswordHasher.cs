using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace DVLD11_PresentationLayer.Global_Classes
{
    internal class clsPasswordHasher
    {
        private const int SaltSize = 16;          // 128 بت salt – قياسي وكافٍ
        private const int HashSize = 32;          // 256 بت output
        private const int Iterations = 600_000;   // قيمة موصى بها 2025–2026 (OWASP)

        /// <summary>
        /// يولّد هاش جديد لكلمة السر (مع salt عشوائي مدمج)
        /// الناتج: صيغة نصية آمنة للتخزين في قاعدة البيانات
        /// </summary>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("كلمة السر لا يمكن أن تكون فارغة");

            byte[] salt = new byte[SaltSize];
            RandomNumberGenerator.Create().GetBytes(salt);        // salt عشوائي آمن
                
            //RandomNumberGenerator.Fill(salt);  // تستخدم مع اصدار احدث من ال .Net ... salt عشوائي آمن   

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(HashSize);

                // نجمع: salt + hash
                byte[] combined = new byte[SaltSize + HashSize];
                Buffer.BlockCopy(salt, 0, combined, 0, SaltSize);
                Buffer.BlockCopy(hash, 0, combined, SaltSize, HashSize);

                // نضيف prefix لتحديد الخوارزمية + iterations (للمرونة المستقبلية)
                string format = $"pbkdf2-sha256${Iterations}${Convert.ToBase64String(combined)}";
                return format;
            }           
        }

        /// <summary>
        /// التحقق من كلمة سر مقابل الهاش المخزن
        /// يرجع true إذا تطابقت، false غير ذلك
        /// </summary>
        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash) || string.IsNullOrEmpty(password))
                return false;

            try
            {
                if (!storedHash.StartsWith("pbkdf2-sha256$"))
                    return false;

                var parts = storedHash.Split('$');
                if (parts.Length != 3)
                    return false;

                int iterations = int.Parse(parts[1]);
                byte[] combined = Convert.FromBase64String(parts[2]);

                if (combined.Length != SaltSize + HashSize)
                    return false;

                byte[] salt = new byte[SaltSize];
                byte[] storedHashBytes = new byte[HashSize];
                Buffer.BlockCopy(combined, 0, salt, 0, SaltSize);
                Buffer.BlockCopy(combined, SaltSize, storedHashBytes, 0, HashSize);

                using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                {
                    byte[] computedHash = pbkdf2.GetBytes(HashSize);

                    // مقارنة آمنة ضد timing attacks
                    // بدل هذا:
                    // return CryptographicOperations.FixedTimeEquals(computedHash, storedHashBytes);

                    // استخدم هذا (constant-time comparison):
                    bool hashesMatch = true;
                    if (computedHash.Length != storedHashBytes.Length)
                    {
                        hashesMatch = false;
                    }
                    else
                    {
                        int diff = 0;
                        for (int i = 0; i < computedHash.Length; i++)
                        {
                            diff |= computedHash[i] ^ storedHashBytes[i];
                        }
                        hashesMatch = (diff == 0);
                    }
                    return hashesMatch;
                }               
            }
            catch
            {
                // في حال أي خطأ (base64 غير صالح، إلخ) → نعتبرها غير مطابقة
                return false;
            }
        }
    }
}