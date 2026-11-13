using System;
using System.Collections.Concurrent;
using System.IO;
using System.Text;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Encodings;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;

namespace MOS.BankHub.VPBank
{
    // =====================================================================
    //  Ma hoa / giai ma / ky / verify theo tai lieu "MSA - API Specification QR Payment v1.7"
    //  - Encrypt : AES-256-GCM (IV 12 byte, tag 128 bit) + RSA-OAEP (SHA-256, MGF1 SHA-256)
    //  - Wire    : [ivLen:4][keyLen:4][IV][encryptedKey][ciphertext] (int big-endian nhu ByteBuffer Java)
    //  - Body    : {"data": Base64(wire)}
    //  - Sign    : JWS RS256 detached (header..signature), payload = wire bytes
    // =====================================================================
    public static class VPBankCrypto
    {
        private const int AES_KEY_SIZE = 32;
        private const int GCM_IV_SIZE = 12;
        private const int GCM_TAG_BITS = 128;

        // Header cố định {"alg":"RS256"}
        private static readonly string HeaderB64 = Base64UrlEncode(Encoding.UTF8.GetBytes("{\"alg\":\"RS256\"}"));
        private static readonly SecureRandom Random = new SecureRandom();
        private static readonly ConcurrentDictionary<string, AsymmetricKeyParameter> KeyCache = new ConcurrentDictionary<string, AsymmetricKeyParameter>();

        /// <summary>
        /// Ma hoa plaintext (JSON) va ky. Tra ve body {"data":"..."} va chu ky detached (gan vao header x-jws-signature).
        /// </summary>
        /// <param name="publicKeyPath">PEM public key / certificate cua ben nhan (VPBank)</param>
        /// <param name="privateKeyPath">PEM private key cua ben gui (doi tac)</param>
        public static string EncryptAndSign(string plaintext, string publicKeyPath, string privateKeyPath, out string signature)
        {
            byte[] wire = Encrypt(Encoding.UTF8.GetBytes(plaintext), LoadKey(publicKeyPath, false));
            signature = SignDetached(wire, LoadKey(privateKeyPath, true));

            JObject body = new JObject();
            body["data"] = Convert.ToBase64String(wire);
            return body.ToString(Newtonsoft.Json.Formatting.None);
        }

        /// <summary>
        /// Verify chu ky va giai ma body {"data":"..."}. Nem SecurityException neu chu ky khong hop le.
        /// </summary>
        /// <param name="publicKeyPath">PEM public key / certificate cua ben gui (VPBank) de verify</param>
        /// <param name="privateKeyPath">PEM private key cua doi tac de giai ma</param>
        public static string VerifyAndDecrypt(string body, string signature, string publicKeyPath, string privateKeyPath)
        {
            byte[] wire = GetWireBytes(body);
            if (!VerifyDetached(wire, signature, LoadKey(publicKeyPath, false)))
            {
                throw new System.Security.SecurityException("Chu ky x-jws-signature khong hop le.");
            }
            return Encoding.UTF8.GetString(Decrypt(wire, LoadKey(privateKeyPath, true)));
        }

        /// <summary>
        /// Lay wire bytes tu body {"data":"<base64>"}. Nem FormatException neu body sai dinh dang.
        /// </summary>
        public static byte[] GetWireBytes(string body)
        {
            if (string.IsNullOrWhiteSpace(body))
                throw new FormatException("Body rong.");

            JObject obj = JObject.Parse(body);
            JToken data = obj["data"] ?? obj["Data"];
            if (data == null || data.Type != JTokenType.String || string.IsNullOrWhiteSpace(data.ToString()))
                throw new FormatException("Body khong co truong data.");

            return Convert.FromBase64String(data.ToString());
        }

        private static byte[] Encrypt(byte[] plaintext, AsymmetricKeyParameter publicKey)
        {
            byte[] aesKey = new byte[AES_KEY_SIZE];
            Random.NextBytes(aesKey);
            byte[] iv = new byte[GCM_IV_SIZE];
            Random.NextBytes(iv);

            GcmBlockCipher gcm = new GcmBlockCipher(new AesEngine());
            gcm.Init(true, new AeadParameters(new KeyParameter(aesKey), GCM_TAG_BITS, iv));
            byte[] ciphertext = new byte[gcm.GetOutputSize(plaintext.Length)];
            int len = gcm.ProcessBytes(plaintext, 0, plaintext.Length, ciphertext, 0);
            gcm.DoFinal(ciphertext, len);

            IAsymmetricBlockCipher rsa = NewOaep();
            rsa.Init(true, publicKey);
            byte[] encryptedKey = rsa.ProcessBlock(aesKey, 0, aesKey.Length);

            using (MemoryStream ms = new MemoryStream())
            {
                WriteInt32BigEndian(ms, iv.Length);
                WriteInt32BigEndian(ms, encryptedKey.Length);
                ms.Write(iv, 0, iv.Length);
                ms.Write(encryptedKey, 0, encryptedKey.Length);
                ms.Write(ciphertext, 0, ciphertext.Length);
                return ms.ToArray();
            }
        }

        private static byte[] Decrypt(byte[] wire, AsymmetricKeyParameter privateKey)
        {
            if (wire == null || wire.Length < 8)
                throw new FormatException("Wire format khong hop le.");

            int ivLen = ReadInt32BigEndian(wire, 0);
            int keyLen = ReadInt32BigEndian(wire, 4);
            if (ivLen <= 0 || keyLen <= 0 || 8 + ivLen + keyLen >= wire.Length)
                throw new FormatException("Wire format khong hop le.");

            byte[] iv = new byte[ivLen];
            Buffer.BlockCopy(wire, 8, iv, 0, ivLen);
            byte[] encryptedKey = new byte[keyLen];
            Buffer.BlockCopy(wire, 8 + ivLen, encryptedKey, 0, keyLen);
            int cipherOffset = 8 + ivLen + keyLen;
            int cipherLen = wire.Length - cipherOffset;

            IAsymmetricBlockCipher rsa = NewOaep();
            rsa.Init(false, privateKey);
            byte[] aesKey = rsa.ProcessBlock(encryptedKey, 0, encryptedKey.Length);

            GcmBlockCipher gcm = new GcmBlockCipher(new AesEngine());
            gcm.Init(false, new AeadParameters(new KeyParameter(aesKey), GCM_TAG_BITS, iv));
            byte[] plain = new byte[gcm.GetOutputSize(cipherLen)];
            int len = gcm.ProcessBytes(wire, cipherOffset, cipherLen, plain, 0);
            len += gcm.DoFinal(plain, len);

            if (len == plain.Length) return plain;
            byte[] result = new byte[len];
            Buffer.BlockCopy(plain, 0, result, 0, len);
            return result;
        }

        private static string SignDetached(byte[] wire, AsymmetricKeyParameter privateKey)
        {
            byte[] input = Encoding.ASCII.GetBytes(HeaderB64 + "." + Base64UrlEncode(wire));
            ISigner signer = SignerUtilities.GetSigner("SHA-256withRSA");
            signer.Init(true, privateKey);
            signer.BlockUpdate(input, 0, input.Length);
            return HeaderB64 + ".." + Base64UrlEncode(signer.GenerateSignature());
        }

        private static bool VerifyDetached(byte[] wire, string detachedJws, AsymmetricKeyParameter publicKey)
        {
            if (string.IsNullOrWhiteSpace(detachedJws)) return false;

            string[] parts = detachedJws.Trim().Split(new[] { ".." }, StringSplitOptions.None);
            if (parts.Length != 2 || string.IsNullOrEmpty(parts[0]) || string.IsNullOrEmpty(parts[1])) return false;

            byte[] signature;
            try
            {
                string header = Encoding.UTF8.GetString(Base64UrlDecode(parts[0]));
                if (!"RS256".Equals((string)JObject.Parse(header)["alg"], StringComparison.Ordinal)) return false;
                signature = Base64UrlDecode(parts[1]);
            }
            catch
            {
                return false;
            }

            byte[] input = Encoding.ASCII.GetBytes(parts[0] + "." + Base64UrlEncode(wire));
            ISigner verifier = SignerUtilities.GetSigner("SHA-256withRSA");
            verifier.Init(false, publicKey);
            verifier.BlockUpdate(input, 0, input.Length);
            return verifier.VerifySignature(signature);
        }

        // RSA/ECB/OAEPPadding voi OAEPParameterSpec("SHA-256", "MGF1", SHA256) phia Java
        private static IAsymmetricBlockCipher NewOaep()
        {
            return new OaepEncoding(new RsaEngine(), new Sha256Digest(), new Sha256Digest(), null);
        }

        // Doc key tu file PEM: PRIVATE KEY / RSA PRIVATE KEY / PUBLIC KEY / CERTIFICATE. Cache theo duong dan.
        private static AsymmetricKeyParameter LoadKey(string pemPath, bool isPrivate)
        {
            if (string.IsNullOrWhiteSpace(pemPath))
                throw new ArgumentNullException("pemPath");

            return KeyCache.GetOrAdd((isPrivate ? "PRI|" : "PUB|") + pemPath, k =>
            {
                using (StringReader reader = new StringReader(File.ReadAllText(pemPath)))
                {
                    object obj = new PemReader(reader).ReadObject();
                    if (obj == null)
                        throw new InvalidOperationException("Khong doc duoc key tu file PEM: " + pemPath);

                    AsymmetricCipherKeyPair pair = obj as AsymmetricCipherKeyPair;
                    if (pair != null) return isPrivate ? pair.Private : pair.Public;

                    Org.BouncyCastle.X509.X509Certificate cert = obj as Org.BouncyCastle.X509.X509Certificate;
                    if (cert != null && !isPrivate) return cert.GetPublicKey();

                    AsymmetricKeyParameter key = obj as AsymmetricKeyParameter;
                    if (key != null && key.IsPrivate == isPrivate) return key;

                    throw new InvalidOperationException("Dinh dang key khong duoc ho tro: " + obj.GetType().Name + " (" + pemPath + ")");
                }
            });
        }

        private static void WriteInt32BigEndian(Stream s, int value)
        {
            s.WriteByte((byte)(value >> 24));
            s.WriteByte((byte)(value >> 16));
            s.WriteByte((byte)(value >> 8));
            s.WriteByte((byte)value);
        }

        private static int ReadInt32BigEndian(byte[] buf, int offset)
        {
            return (buf[offset] << 24) | (buf[offset + 1] << 16) | (buf[offset + 2] << 8) | buf[offset + 3];
        }

        private static string Base64UrlEncode(byte[] data)
        {
            return Convert.ToBase64String(data).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        }

        private static byte[] Base64UrlDecode(string s)
        {
            string t = s.Replace('-', '+').Replace('_', '/');
            switch (t.Length % 4)
            {
                case 2: t += "=="; break;
                case 3: t += "="; break;
            }
            return Convert.FromBase64String(t);
        }
    }
}
