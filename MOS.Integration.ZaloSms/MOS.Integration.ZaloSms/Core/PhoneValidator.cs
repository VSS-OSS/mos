using System;
using System.Text.RegularExpressions;

namespace MOS.Integration.ZaloSms
{
    public interface IPhoneValidator
    {
        bool ValidateFormat(string phoneNumber);
        string NormalizePhoneNumber(string phoneNumber);
    }

    /// <summary>
    /// Simple phone validator for Vietnamese phone numbers compatible with Zalo API.
    /// Accepts formats like 0987..., 84987..., +84987..., and normalizes to 84xxxxxxxxx.
    /// </summary>
    public class PhoneValidator : IPhoneValidator
    {
        private static readonly Regex DigitsRegex = new Regex("[^0-9]", RegexOptions.Compiled);

        public bool ValidateFormat(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                return false;
            }

            string normalized = NormalizePhoneNumber(phoneNumber);
            if (normalized == null)
            {
                return false;
            }

            // Expect 84 + 9 digits = 11 digits total
            return normalized.Length == 11 && normalized.StartsWith("84", StringComparison.Ordinal);
        }

        public string NormalizePhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                return null;
            }

            // Keep only digits
            string digits = DigitsRegex.Replace(phoneNumber, string.Empty);

            if (digits.Length == 0)
            {
                return null;
            }

            if (digits.StartsWith("84", StringComparison.Ordinal))
            {
                return digits;
            }

            // Local mobile number starting with 0 and length 10 -> 84 + last 9 digits
            if (digits.StartsWith("0", StringComparison.Ordinal) && digits.Length == 10)
            {
                return "84" + digits.Substring(1);
            }

            // Number without leading 0 but 9 digits -> assume VN mobile without country code
            if (!digits.StartsWith("0", StringComparison.Ordinal) && digits.Length == 9)
            {
                return "84" + digits;
            }

            return null;
        }
    }
}
