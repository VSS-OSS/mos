using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Encodings;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;
using System;
using System.IO;
using System.Text;

namespace MOS.MANAGER.HisTransReq.TCB
{
    /// <summary>
    /// Ma hoa / giai ma / ky so cho ket noi Techcombank QR247 (OneMount TPay).
    ///
    /// Thuat toan RSA_AES256 theo dac ta TCB:
    ///   Encrypt: combined = RSA_PKCS1(aesKey, publicKeyNguoiNhan) || IV || cipherText || tag
    ///            data     = Base64(combined)
    ///   Decrypt: tach nguoc lai theo dung thu tu tren
    ///   Sign   : Base64(RSA_SHA256(UTF8(chuoi_data_base64), privateKeyNguoiGui))
    ///
    /// LUU Y: ky/verify thuc hien tren CHUOI data DA BASE64, khong phai tren plaintext JSON.
    ///
    /// .NET Framework khong co System.Security.Cryptography.AesGcm nen bat buoc dung BouncyCastle.
    /// BouncyCastle.Cryptography 2.0.0 duoc keo vao qua ProjectReference MOS.BankHub.
    /// </summary>
    internal static class TCBCrypto
    {
        internal const int AES_KEY_LEN = 32;   // AES-256
        internal const int IV_LEN = 16;        // theo sample code cua TCB (khong phai 12 nhu chuan GCM)
        internal const int TAG_LEN = 16;       // 128 bit

        #region Doc khoa PEM

        /// <summary>
        /// Doc public key tu file PEM. Ho tro "BEGIN PUBLIC KEY", "BEGIN RSA PUBLIC KEY" va certificate.
        /// </summary>
        internal static RsaKeyParameters ReadPublicKey(string pemPath)
        {
            if (string.IsNullOrWhiteSpace(pemPath)) throw new ArgumentNullException("pemPath");
            if (!File.Exists(pemPath)) throw new FileNotFoundException("Khong tim thay file public key TCB", pemPath);

            using (StreamReader reader = new StreamReader(pemPath))
            {
                return ToPublicKey(new PemReader(reader).ReadObject());
            }
        }

        /// <summary>
        /// Doc private key tu file PEM. Ho tro PKCS#1 ("BEGIN RSA PRIVATE KEY") va PKCS#8 ("BEGIN PRIVATE KEY").
        /// </summary>
        internal static RsaPrivateCrtKeyParameters ReadPrivateKey(string pemPath)
        {
            if (string.IsNullOrWhiteSpace(pemPath)) throw new ArgumentNullException("pemPath");
            if (!File.Exists(pemPath)) throw new FileNotFoundException("Khong tim thay file private key TCB", pemPath);

            using (StreamReader reader = new StreamReader(pemPath))
            {
                return ToPrivateKey(new PemReader(reader).ReadObject());
            }
        }

        /// <summary>Doc public key tu chuoi PEM (dung cho unit test).</summary>
        internal static RsaKeyParameters ReadPublicKeyFromString(string pem)
        {
            using (StringReader reader = new StringReader(pem))
            {
                return ToPublicKey(new PemReader(reader).ReadObject());
            }
        }

        /// <summary>Doc private key tu chuoi PEM (dung cho unit test).</summary>
        internal static RsaPrivateCrtKeyParameters ReadPrivateKeyFromString(string pem)
        {
            using (StringReader reader = new StringReader(pem))
            {
                return ToPrivateKey(new PemReader(reader).ReadObject());
            }
        }

        private static RsaKeyParameters ToPublicKey(object pemObject)
        {
            if (pemObject == null) throw new InvalidOperationException("Noi dung PEM public key khong hop le");

            RsaKeyParameters direct = pemObject as RsaKeyParameters;
            if (direct != null && !direct.IsPrivate) return direct;

            AsymmetricCipherKeyPair pair = pemObject as AsymmetricCipherKeyPair;
            if (pair != null) return (RsaKeyParameters)pair.Public;

            X509Certificate cert = pemObject as X509Certificate;
            if (cert != null) return (RsaKeyParameters)cert.GetPublicKey();

            throw new InvalidOperationException("Khong doc duoc RSA public key tu PEM. Kieu doc duoc: " + pemObject.GetType().FullName);
        }

        private static RsaPrivateCrtKeyParameters ToPrivateKey(object pemObject)
        {
            if (pemObject == null) throw new InvalidOperationException("Noi dung PEM private key khong hop le");

            AsymmetricCipherKeyPair pair = pemObject as AsymmetricCipherKeyPair;   // PKCS#1
            if (pair != null) return (RsaPrivateCrtKeyParameters)pair.Private;

            RsaPrivateCrtKeyParameters direct = pemObject as RsaPrivateCrtKeyParameters;   // PKCS#8
            if (direct != null) return direct;

            throw new InvalidOperationException("Khong doc duoc RSA private key tu PEM. Kieu doc duoc: " + pemObject.GetType().FullName);
        }

        #endregion

        #region Encrypt / Decrypt (RSA_AES256-GCM)

        /// <summary>
        /// Ma hoa plaintext bang public key cua ben nhan.
        /// Tra ve chuoi Base64 dat vao truong "data" cua body.
        /// </summary>
        internal static string Encrypt(string plainText, RsaKeyParameters receiverPublicKey)
        {
            if (plainText == null) throw new ArgumentNullException("plainText");
            if (receiverPublicKey == null) throw new ArgumentNullException("receiverPublicKey");

            SecureRandom random = new SecureRandom();
            byte[] aesKey = new byte[AES_KEY_LEN];
            byte[] iv = new byte[IV_LEN];
            random.NextBytes(aesKey);
            random.NextBytes(iv);

            // RSA PKCS#1 v1.5 (dung OPENSSL_PKCS1_PADDING nhu sample code cua TCB, KHONG phai OAEP)
            Pkcs1Encoding rsa = new Pkcs1Encoding(new RsaEngine());
            rsa.Init(true, receiverPublicKey);
            byte[] encryptedKey = rsa.ProcessBlock(aesKey, 0, aesKey.Length);

            // AES-256-GCM. BouncyCastle noi san tag vao cuoi cipherText.
            byte[] plain = Encoding.UTF8.GetBytes(plainText);
            GcmBlockCipher gcm = new GcmBlockCipher(new AesEngine());
            gcm.Init(true, new AeadParameters(new KeyParameter(aesKey), TAG_LEN * 8, iv, null));
            byte[] cipherAndTag = new byte[gcm.GetOutputSize(plain.Length)];
            int len = gcm.ProcessBytes(plain, 0, plain.Length, cipherAndTag, 0);
            gcm.DoFinal(cipherAndTag, len);

            byte[] combined = new byte[encryptedKey.Length + iv.Length + cipherAndTag.Length];
            Buffer.BlockCopy(encryptedKey, 0, combined, 0, encryptedKey.Length);
            Buffer.BlockCopy(iv, 0, combined, encryptedKey.Length, iv.Length);
            Buffer.BlockCopy(cipherAndTag, 0, combined, encryptedKey.Length + iv.Length, cipherAndTag.Length);

            return Convert.ToBase64String(combined);
        }

        /// <summary>
        /// Giai ma chuoi Base64 nhan duoc bang private key cua minh.
        /// Nem InvalidCipherTextException neu tag GCM sai (du lieu bi sua).
        /// </summary>
        internal static string Decrypt(string base64Data, RsaPrivateCrtKeyParameters ownPrivateKey)
        {
            if (string.IsNullOrWhiteSpace(base64Data)) throw new ArgumentNullException("base64Data");
            if (ownPrivateKey == null) throw new ArgumentNullException("ownPrivateKey");

            byte[] raw = Convert.FromBase64String(base64Data);

            // Do dai khoi RSA suy ra tu modulus, khong hard-code 256 de con dung duoc neu doi sang RSA-3072/4096
            int rsaBlockLen = (ownPrivateKey.Modulus.BitLength + 7) / 8;

            if (raw.Length <= rsaBlockLen + IV_LEN + TAG_LEN)
            {
                throw new InvalidOperationException(string.Format(
                    "Do dai du lieu TCB khong hop le. rawLen={0}, toi thieu can > {1}",
                    raw.Length, rsaBlockLen + IV_LEN + TAG_LEN));
            }

            byte[] encryptedKey = new byte[rsaBlockLen];
            byte[] iv = new byte[IV_LEN];
            int cipherAndTagLen = raw.Length - rsaBlockLen - IV_LEN;
            byte[] cipherAndTag = new byte[cipherAndTagLen];

            Buffer.BlockCopy(raw, 0, encryptedKey, 0, rsaBlockLen);
            Buffer.BlockCopy(raw, rsaBlockLen, iv, 0, IV_LEN);
            Buffer.BlockCopy(raw, rsaBlockLen + IV_LEN, cipherAndTag, 0, cipherAndTagLen);

            Pkcs1Encoding rsa = new Pkcs1Encoding(new RsaEngine());
            rsa.Init(false, ownPrivateKey);
            byte[] aesKey = rsa.ProcessBlock(encryptedKey, 0, encryptedKey.Length);

            GcmBlockCipher gcm = new GcmBlockCipher(new AesEngine());
            gcm.Init(false, new AeadParameters(new KeyParameter(aesKey), TAG_LEN * 8, iv, null));
            byte[] output = new byte[gcm.GetOutputSize(cipherAndTagLen)];
            int len = gcm.ProcessBytes(cipherAndTag, 0, cipherAndTagLen, output, 0);
            len += gcm.DoFinal(output, len);

            return Encoding.UTF8.GetString(output, 0, len);
        }

        #endregion

        #region Sign / Verify (SHA256withRSA)

        /// <summary>
        /// Ky so tren CHUOI data (da Base64) bang private key cua minh. Tra ve Base64 chu ky.
        /// </summary>
        internal static string Sign(string data, RsaPrivateCrtKeyParameters ownPrivateKey)
        {
            if (data == null) throw new ArgumentNullException("data");
            if (ownPrivateKey == null) throw new ArgumentNullException("ownPrivateKey");

            ISigner signer = SignerUtilities.GetSigner("SHA256withRSA");
            signer.Init(true, ownPrivateKey);
            byte[] buf = Encoding.UTF8.GetBytes(data);
            signer.BlockUpdate(buf, 0, buf.Length);
            return Convert.ToBase64String(signer.GenerateSignature());
        }

        /// <summary>
        /// Verify chu ky cua ben gui tren CHUOI data (da Base64).
        /// Khong nem exception ra ngoai: moi loi deu coi la verify that bai.
        /// </summary>
        internal static bool Verify(string data, string signatureBase64, RsaKeyParameters senderPublicKey)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(data) || string.IsNullOrWhiteSpace(signatureBase64) || senderPublicKey == null)
                {
                    return false;
                }

                ISigner signer = SignerUtilities.GetSigner("SHA256withRSA");
                signer.Init(false, senderPublicKey);
                byte[] buf = Encoding.UTF8.GetBytes(data);
                signer.BlockUpdate(buf, 0, buf.Length);
                return signer.VerifySignature(Convert.FromBase64String(signatureBase64));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("TCBCrypto.Verify loi: " + ex.Message);
                return false;
            }
        }

        #endregion
    }
}
