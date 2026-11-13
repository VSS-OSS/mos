using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.PVcombank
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
        //public static string Sign(string data, string privatekey, string passpharse, string hashAlg)
        //{
        //    UTF8Encoding encoding = new UTF8Encoding();
        //    RSACryptoServiceProvider rsaCSP = new RSACryptoServiceProvider();
        //    //X509Certificate2 cert = new X509Certificate2(privatekey, passpharse, X509KeyStorageFlags.Exportable);
        //    X509Certificate2 cert = new X509Certificate2(privatekey, passpharse, X509KeyStorageFlags.Exportable | X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet);
        //    rsaCSP.FromXmlString(cert.PrivateKey.ToXmlString(true));

        //    return Convert.ToBase64String(rsaCSP.SignData(encoding.GetBytes(data), CryptoConfig.MapNameToOID(hashAlg)));
        //}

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
            byte[] bufData = encoding.GetBytes(data);
            byte[] signature = Convert.FromBase64String(signedData);
            // Đọc public key từ file PEM
            RSAParameters publicKeya = ReadPublicKeyFromPemFile(publickey);
            // Kiểm tra chữ ký
            bool isVerified = VerifyData(bufData, signature, publicKeya, hashAlg);
            return isVerified;
        }
        static RSAParameters ReadPublicKeyFromPemFile(string publicKeyPath)
        {
            using (StreamReader reader = new StreamReader(publicKeyPath))
            {
                PemReader pemReader = new PemReader(reader);
                RsaKeyParameters publicKey = (RsaKeyParameters)pemReader.ReadObject();
                return DotNetUtilities.ToRSAParameters(publicKey);
            }
        }
        public static bool VerifyData(byte[] data, byte[] signature, RSAParameters publicKey, string hashAlg)
        {
            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
            {
                rsa.ImportParameters(publicKey);
                // Xác minh dữ liệu băm SHA512 với chữ ký
                return rsa.VerifyData(data, CryptoConfig.MapNameToOID(hashAlg), signature);
            }
        }

        //static void Main()
        //{
        //    // Đọc private key từ file PEM
        //    string privateKeyPath = "private_key.pem";
        //    RSAParameters privateKey = ReadPrivateKeyFromPemFile(privateKeyPath);

        //    // Đọc public key từ file PEM
        //    string publicKeyPath = "public_key.pem";
        //    RSAParameters publicKey = ReadPublicKeyFromPemFile(publicKeyPath);

        //    // Dữ liệu cần ký
        //    string message = "Hello, RSA!";
        //    byte[] messageBytes = Encoding.UTF8.GetBytes(message);

        //    // Ký dữ liệu
        //    byte[] signature = SignData(messageBytes, privateKey);

        //    // Kiểm tra chữ ký
        //    bool isVerified = VerifyData(messageBytes, signature, publicKey);

        //    Console.WriteLine("Signature Verified: " + isVerified);
        //}

        //static RSAParameters ReadPrivateKeyFromPemFile(string privateKeyPath)
        //{
        //    using (StreamReader reader = new StreamReader(privateKeyPath))
        //    {
        //        PemReader pemReader = new PemReader(reader);
        //        AsymmetricCipherKeyPair keyPair = (AsymmetricCipherKeyPair)pemReader.ReadObject();
        //        RsaPrivateCrtKeyParameters privateKey = (RsaPrivateCrtKeyParameters)keyPair.Private;
        //        return DotNetUtilities.ToRSAParameters(privateKey);
        //    }
        //}

        //public static byte[] SignData(byte[] data, RSAParameters privateKey)
        //{
        //    using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
        //    {
        //        rsa.ImportParameters(privateKey);
        //        // Băm dữ liệu bằng SHA512 và ký
        //        return rsa.SignData(data, CryptoConfig.MapNameToOID("SHA512"));
        //    }
        //}
    }
}
