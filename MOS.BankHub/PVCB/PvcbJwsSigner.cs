using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using System.IO;

namespace MOS.BankHub.PVCB
{
    // =====================================================================
    //  JWS-SIGNATURE (Detached JWS, RS512) - tương đương JwsUtils (Java)
    // =====================================================================
    public static class PvcbJwsSigner
    {
        // Header cố định {"alg":"RS512"} -> base64url = eyJhbGciOiJSUzUxMiJ9
        private static readonly string HeaderB64 =
            Base64UrlEncode(Encoding.UTF8.GetBytes("{\"alg\":\"RS512\"}"));

        /// <summary>
        /// Ký detached JWS toàn bộ payload. Trả về chuỗi: {headerB64}..{signatureB64}.
        /// </summary>
        public static string SignDetached(string payload, string privateKeyPem)
        {
            AsymmetricKeyParameter privateKey = ReadKeyFromFile(privateKeyPem);

            // Signing input (RFC 7515 §5.1): base64url(header) + "." + base64url(payload)
            string payloadB64 = Base64UrlEncode(Encoding.UTF8.GetBytes(payload));
            string signingInput = HeaderB64 + "." + payloadB64;

            ISigner signer = SignerUtilities.GetSigner("SHA-512withRSA");
            signer.Init(true, privateKey);
            byte[] input = Encoding.ASCII.GetBytes(signingInput);
            signer.BlockUpdate(input, 0, input.Length);
            byte[] sig = signer.GenerateSignature();

            // Detached: bỏ payload, chỉ giữ header..signature
            return HeaderB64 + ".." + Base64UrlEncode(sig);
        }

        /// <summary>
        /// Verify detached JWS với payload (response body) và public key PVCB.
        /// </summary>
        public static bool VerifyDetached(string payload, string detachedJws, string publicKeyPem)
        {
            if (string.IsNullOrEmpty(detachedJws)) return false;

            string[] parts = detachedJws.Split(new[] { ".." }, StringSplitOptions.None);
            if (parts.Length != 2) return false;

            string encodedHeader = parts[0];
            byte[] signature;
            try { signature = Base64UrlDecode(parts[1]); }
            catch { return false; }

            string payloadB64 = Base64UrlEncode(Encoding.UTF8.GetBytes(payload));
            string signingInput = encodedHeader + "." + payloadB64;

            AsymmetricKeyParameter publicKey = ReadKeyFromFile(publicKeyPem);
            ISigner verifier = SignerUtilities.GetSigner("SHA-512withRSA");
            verifier.Init(false, publicKey);
            byte[] input = Encoding.ASCII.GetBytes(signingInput);
            verifier.BlockUpdate(input, 0, input.Length);
            return verifier.VerifySignature(signature);
        }

        // Đọc key từ đường dẫn PEM. Tự nhận biết private/public, PKCS#8/PKCS#1.
        private static AsymmetricKeyParameter ReadKeyFromFile(string pemPath)
        {
            return ReadKey(File.ReadAllText(pemPath));
        }

        // Đọc key từ PEM. Tự nhận biết private/public, PKCS#8/PKCS#1.
        private static AsymmetricKeyParameter ReadKey(string pem)
        {
            using (var reader = new StringReader(pem))
            {
                object obj = new PemReader(reader).ReadObject();
                if (obj == null)
                    throw new InvalidOperationException("Không đọc được key từ chuỗi PEM.");

                var pair = obj as AsymmetricCipherKeyPair;
                if (pair != null) return pair.Private;            // PKCS#1 private (RSA PRIVATE KEY)

                var keyParam = obj as AsymmetricKeyParameter;
                if (keyParam != null) return keyParam;            // PKCS#8 private / public

                throw new InvalidOperationException(
                    "Định dạng key không được hỗ trợ: " + obj.GetType().Name);
            }
        }

        private static string Base64UrlEncode(byte[] data)
        {
            return Convert.ToBase64String(data)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');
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
