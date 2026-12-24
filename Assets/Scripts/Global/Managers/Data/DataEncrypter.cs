using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using System.Xml.Serialization;

public static class DataEncrypter
{
    public static string Serialize<T>(this T toSerialize)
    {
        XmlSerializer xml = new XmlSerializer(typeof(T));
        StringWriter writer = new StringWriter();

        xml.Serialize(writer, toSerialize);
        return writer.ToString();
    }

    public static T Deserialize<T>(this string toDeserialize)
    {
        XmlSerializer xml = new XmlSerializer(typeof(T));
        StringReader reader = new StringReader(toDeserialize);

        return (T)xml.Deserialize(reader);
    }

    private static string hashKey = "25$%*C@M3LD@$45%&^`df42 v23^^32dfdyert3w52v12 34321rer*^#!@@!#!@#";

    public static string Encrypt(string stringToEncrypt)
    {
        byte[] data = UTF8Encoding.UTF8.GetBytes(stringToEncrypt);
        using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider())
        {
            byte[] key = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(hashKey));
            using (TripleDESCryptoServiceProvider trip = new TripleDESCryptoServiceProvider() {Key = key, Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7 })
            {
                ICryptoTransform crTransform = trip.CreateEncryptor();
                byte[] results = crTransform.TransformFinalBlock(data, 0, data.Length);
                return Convert.ToBase64String(results, 0, results.Length);
            }
        }
    }

    public static string Decrypt(string stringToDecrypt)
    {
        byte[] data = Convert.FromBase64String(stringToDecrypt);
        using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider())
        {
            byte[] key = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(hashKey));
            using (TripleDESCryptoServiceProvider trip = new TripleDESCryptoServiceProvider() { Key = key, Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7 })
            {
                ICryptoTransform crTransform = trip.CreateDecryptor();
                byte[] results = crTransform.TransformFinalBlock(data, 0, data.Length);
                return UTF8Encoding.UTF8.GetString(results);
            }
        }
    }
}
