using MOS.MANAGER.Config;
using System;
using System.Security.Cryptography;
using System.Text;

namespace MOS.MANAGER.IHanoi
{
    /// <summary>
    /// Token cap cho iHanoi Gateway: base64url("username|het_han") + "." + base64url(HMACSHA256).
    /// Token tu chua thoi han va chu ky nen khong can luu tren may chu: restart IIS
    /// hoac chay nhieu may chu thi token van dung duoc, chi can cung TokenSecret.
    /// </summary>
    internal class IHanoiToken
    {
        private static readonly DateTime EPOCH = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        internal static string Create(string username, long expireSeconds)
        {
            long expire = NowUnix() + expireSeconds;
            string payload = Base64UrlEncode(Encoding.UTF8.GetBytes(username + "|" + expire));
            return payload + "." + Sign(payload, HisIHanoiCFG.TOKEN_SECRET);
        }

        internal static bool IsValid(string token)
        {
            string secret = HisIHanoiCFG.TOKEN_SECRET;
            if (String.IsNullOrEmpty(secret) || String.IsNullOrWhiteSpace(token)) return false;

            string[] parts = token.Trim().Split('.');
            if (parts.Length != 2) return false;
            if (!FixedTimeEquals(Sign(parts[0], secret), parts[1])) return false;

            string[] values;
            try
            {
                values = Encoding.UTF8.GetString(Base64UrlDecode(parts[0])).Split('|');
            }
            catch (FormatException)
            {
                return false;
            }
            long expire;
            return values.Length == 2
                && values[0] == HisIHanoiCFG.USERNAME
                && long.TryParse(values[1], out expire)
                && expire > NowUnix();
        }

        /// <summary>So sanh khong lo thoi gian theo vi tri ky tu sai.</summary>
        internal static bool FixedTimeEquals(string a, string b)
        {
            if (a == null || b == null) return false;
            byte[] x = Encoding.UTF8.GetBytes(a);
            byte[] y = Encoding.UTF8.GetBytes(b);
            int diff = x.Length ^ y.Length;
            for (int i = 0; i < x.Length && i < y.Length; i++)
            {
                diff |= x[i] ^ y[i];
            }
            return diff == 0;
        }

        private static string Sign(string payload, string secret)
        {
            using (HMACSHA256 hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret)))
            {
                return Base64UrlEncode(hmac.ComputeHash(Encoding.UTF8.GetBytes(payload)));
            }
        }

        private static long NowUnix()
        {
            return (long)(DateTime.UtcNow - EPOCH).TotalSeconds;
        }

        private static string Base64UrlEncode(byte[] data)
        {
            return Convert.ToBase64String(data).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        }

        private static byte[] Base64UrlDecode(string value)
        {
            string s = value.Replace('-', '+').Replace('_', '/');
            switch (s.Length % 4)
            {
                case 2: s += "=="; break;
                case 3: s += "="; break;
            }
            return Convert.FromBase64String(s);
        }
    }
}
