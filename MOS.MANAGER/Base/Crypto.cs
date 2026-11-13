using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;
using MOS.TDO;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Encodings;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
namespace MOS.MANAGER.Base
{
    class Crypto
    {
        /// <summary>
        /// This function is used to sign string data.
        /// </summary>
        /// <param name="data">String for signing</param>
        /// <param name="privatekey">Full filename to Private key</param>
        /// <param name="passpharse">Passpharse to access private key</param>
        /// <param name="hashAlg">SHA1-SHA256-SHA512</param>
        /// <returns>String base64</returns>
        public static string Sign(string data, string privatekey, string passpharse, string hashAlg)
        {
            UTF8Encoding encoding = new UTF8Encoding();
            RSACryptoServiceProvider rsaCSP = new RSACryptoServiceProvider();
            //X509Certificate2 cert = new X509Certificate2(privatekey, passpharse, X509KeyStorageFlags.Exportable);
            X509Certificate2 cert = new X509Certificate2(privatekey, passpharse, X509KeyStorageFlags.Exportable | X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet);
            rsaCSP.FromXmlString(cert.PrivateKey.ToXmlString(true));

            return Convert.ToBase64String(rsaCSP.SignData(encoding.GetBytes(data), CryptoConfig.MapNameToOID(hashAlg)));
        }

        /// <summary>
        /// This function is used to verify string data.
        /// </summary>
        /// <param name="signedData">Signature value (string base64)</param>
        /// <param name="data">String for signing</param>
        /// <param name="publickey">Full filename to Public key</param>
        /// <param name="hashAlg">SHA1 or SHA256</param>
        /// <returns>true: verify successful; false: verify fail</returns>
        public static bool Verify(string signedData, string data, string publickey, string hashAlg)
        {
            UTF8Encoding encoding = new UTF8Encoding();
            RSACryptoServiceProvider rsaCSP = new RSACryptoServiceProvider();

            byte[] bufData = encoding.GetBytes(data);

            byte[] bufSigned = Convert.FromBase64String(signedData);

            X509Certificate2 cert = new X509Certificate2(publickey);
            rsaCSP = (RSACryptoServiceProvider)cert.PublicKey.Key;

            return rsaCSP.VerifyData(bufData, CryptoConfig.MapNameToOID(hashAlg), bufSigned);
        }


        /// <summary>
        /// This function is used to sign string data.
        /// </summary>
        /// <param name="data">String for signing</param>
        /// <param name="privatekey">Full filename to Private key</param>
        /// <param name="passpharse">Passpharse to access private key</param>
        /// <param name="hashAlg">SHA1-SHA256-SHA512</param>
        /// <returns>String base64</returns>
        public static string PgpSign(string data, string publickey, string hashAlg)
        {
            UTF8Encoding encoding = new UTF8Encoding();
            RSACryptoServiceProvider rsaCSP = new RSACryptoServiceProvider();
            X509Certificate2 cert = new X509Certificate2(publickey);
            rsaCSP = (RSACryptoServiceProvider)cert.PublicKey.Key;
            return Convert.ToBase64String(rsaCSP.SignData(encoding.GetBytes(data), CryptoConfig.MapNameToOID(hashAlg)));
        }

        /// <summary>
        /// This function is used to verify string data.
        /// </summary>
        /// <param name="signedData">Signature value (string base64)</param>
        /// <param name="data">String for signing</param>
        /// <param name="publickey">Full filename to Public key</param>
        /// <param name="hashAlg">SHA1 or SHA256</param>
        /// <returns>true: verify successful; false: verify fail</returns>
        public static bool PgpVerify(string signedData, string data, string privatekey, string passpharse, string hashAlg)
        {
            UTF8Encoding encoding = new UTF8Encoding();
            RSACryptoServiceProvider rsaCSP = new RSACryptoServiceProvider();

            byte[] bufData = encoding.GetBytes(data);

            byte[] bufSigned = Convert.FromBase64String(signedData);

            X509Certificate2 cert = new X509Certificate2(privatekey, passpharse, X509KeyStorageFlags.Exportable | X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet);
            rsaCSP.FromXmlString(cert.PrivateKey.ToXmlString(true));
            return rsaCSP.VerifyData(bufData, CryptoConfig.MapNameToOID(hashAlg), bufSigned);
        }

        public static string AESEncrypt(string plainText, string base64Key, string base64IV)
        {
            byte[] key = Convert.FromBase64String(base64Key);
            byte[] iv = Convert.FromBase64String(base64IV);
            byte[] plaintextBytes = Encoding.UTF8.GetBytes(plainText);

            // Tag length: 128 bits
            AeadParameters parameters = new AeadParameters(new KeyParameter(key), 128, iv, null);
            IBufferedCipher cipher = CipherUtilities.GetCipher("AES/GCM/NoPadding");
            cipher.Init(true, parameters);

            byte[] cipherBytes = cipher.DoFinal(plaintextBytes);
            return Convert.ToBase64String(cipherBytes);
        }

        public static string AESDecrypt(string cipherTextBase64, string base64Key, string base64IV)
        {
            byte[] key = Convert.FromBase64String(base64Key);
            byte[] iv = Convert.FromBase64String(base64IV);
            byte[] cipherBytes = Convert.FromBase64String(cipherTextBase64);

            AeadParameters parameters = new AeadParameters(new KeyParameter(key), 128, iv, null);
            IBufferedCipher cipher = CipherUtilities.GetCipher("AES/GCM/NoPadding");
            cipher.Init(false, parameters);

            byte[] plainBytes = cipher.DoFinal(cipherBytes);
            return Encoding.UTF8.GetString(plainBytes);
        }

        public static T AESDecryptToObject<T>(string cipherText, string base64Key, string base64IV)
        {
            string json = AESDecrypt(cipherText, base64Key, base64IV);
            return JsonConvert.DeserializeObject<T>(json);
        }

        // Hàm generate AES Key + IV
        public static AESKeyDto GenerateKeyIV()
        {
            using (Aes aes = Aes.Create())
            {
                aes.KeySize = 128;
                aes.GenerateKey();
                aes.GenerateIV();
                return new AESKeyDto(Convert.ToBase64String(aes.Key), Convert.ToBase64String(aes.IV));
            }
        }

        public static string EncryptWithPublicKey(string plainText, string publicKeyPath)
        {
            AsymmetricKeyParameter publicKey = LoadPublicKey(publicKeyPath);

            var engine = new Pkcs1Encoding(new RsaEngine());
            engine.Init(true, publicKey); // true = encrypt

            byte[] data = Encoding.UTF8.GetBytes(plainText);
            byte[] cipher = engine.ProcessBlock(data, 0, data.Length);

            return Convert.ToBase64String(cipher);
        }

        private static AsymmetricKeyParameter LoadPublicKey(string publicKeyPath)
        {
            using (var reader = File.OpenText(publicKeyPath))
            {
                PemReader pemReader = new PemReader(reader);
                object pemObject = pemReader.ReadObject();

                if (pemObject is AsymmetricKeyParameter)
                {
                    return (AsymmetricKeyParameter)pemObject;
                }
                else if (pemObject is Org.BouncyCastle.X509.X509Certificate)
                {
                    var cert = (Org.BouncyCastle.X509.X509Certificate)pemObject;
                    return cert.GetPublicKey();
                }
                else
                {
                    throw new Exception("Không thể đọc public key từ file PEM");
                }
            }
        }

        public static string DecryptWithPrivateKey(string cipherTextBase64, string privateKeyPath)
        {
            AsymmetricKeyParameter privateKey = LoadPrivateKey(privateKeyPath);

            var engine = new Pkcs1Encoding(new RsaEngine());
            engine.Init(false, privateKey); // false = decrypt

            byte[] cipherBytes = Convert.FromBase64String(cipherTextBase64);
            byte[] plainBytes = engine.ProcessBlock(cipherBytes, 0, cipherBytes.Length);

            return Encoding.UTF8.GetString(plainBytes);
        }

        public static AsymmetricKeyParameter LoadPrivateKey(string path)
        {
            using (var reader = File.OpenText(path))
            {
                PemReader pemReader = new PemReader(reader);
                object obj = pemReader.ReadObject();

                var keyPair = obj as AsymmetricCipherKeyPair;
                if (keyPair != null)
                {
                    return keyPair.Private;
                }
                else
                {
                    return (AsymmetricKeyParameter)obj;
                }
            }
        }

    }
}
