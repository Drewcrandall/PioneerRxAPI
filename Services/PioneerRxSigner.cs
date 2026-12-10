using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace PioneerRxAPI.Services
{
    /// <summary>
    /// Builds the three headers every Enterprise API request needs. The signature is
    /// Base64(SHA512(UTF-16LE(timestamp + sharedSecret))).
    /// </summary>
    public static class PioneerRxSigner
    {
        public const string TimestampFormat = "yyyy-MM-ddTHH:mm:ss.ffffffZ";

        public static string CreateSignature(string timestamp, string sharedSecret)
        {
            byte[] salted = Encoding.Unicode.GetBytes(timestamp + sharedSecret);
            return Convert.ToBase64String(SHA512.HashData(salted));
        }

        public static void AddHeaders(HttpRequestMessage request, string apiKey, string sharedSecret)
        {
            string timestamp = DateTime.UtcNow.ToString(TimestampFormat, CultureInfo.InvariantCulture);
            request.Headers.TryAddWithoutValidation("prx-api-key", apiKey);
            request.Headers.TryAddWithoutValidation("prx-timestamp", timestamp);
            request.Headers.TryAddWithoutValidation("prx-signature", CreateSignature(timestamp, sharedSecret));
        }
    }
}
