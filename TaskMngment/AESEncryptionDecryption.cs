using System.Security.Cryptography;
using System.Text;

namespace TaskMngment
{
    public class AESEncryptionDecryption
    {
        //secret key valid when Total character is 32 otherwise invalid.
        public static string secret_Key = "Yp2s5v8y/B?E(H+MbQeThWmZq4t6w9z$";
        public static byte[] Key = Encoding.UTF8.GetBytes(secret_Key);
        public static AesManaged aes = new AesManaged();
        public static byte[] IV = aes.IV;

        public static string Encrypt(string plainText)
        {
            // Check arguments.
            if (plainText == null || plainText.Length <= 0)
                throw new ArgumentNullException("Data is Null");
            if (Key == null || Key.Length <= 0)
                throw new ArgumentNullException("Key is Null");
            if (IV == null || IV.Length <= 0)
                throw new ArgumentNullException("IV is Null");
            string encrytMessage = null;

            ICryptoTransform encryptor = aes.CreateEncryptor(Key, IV);
            // Create MemoryStream    
            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                {
                    using (StreamWriter sw = new StreamWriter(cs))
                        sw.Write(plainText);
                    encrytMessage = Convert.ToBase64String(ms.ToArray());
                }
            }
            return encrytMessage;
        }

        public static string Decrypt(string encrytMessage)
        {
            // Check arguments.
            if (encrytMessage == null || encrytMessage.Length <= 0)
                throw new ArgumentNullException("encrytMessage is Null");
            if (Key == null || Key.Length <= 0)
                throw new ArgumentNullException("Key is Null");
            if (IV == null || IV.Length <= 0)
                throw new ArgumentNullException("IV is Null");
            string decryptMessage = null;

            byte[] getBytesMessage = Convert.FromBase64String(encrytMessage);
            //byte[] getBytesMessage =  Convert. encrytMessage;
            // Create a decryptor    
            ICryptoTransform decryptor = aes.CreateDecryptor(Key, IV);
            using (MemoryStream ms = new MemoryStream(getBytesMessage))
            {
                using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                {
                    using (StreamReader reader = new StreamReader(cs))
                        decryptMessage = reader.ReadToEnd();
                }
            }
            return decryptMessage;
        }
    }
}
