using System.Security.Cryptography;

namespace Briser.Common
{
    public static class IntegrityChecker
    {
        public static bool VerifyFile(string filePath, string expectedHash)
        {
            if (!File.Exists(filePath)) return false;

            using (var sha256 = SHA256.Create())
            {
                using (var stream = File.OpenRead(filePath))
                {
                    byte[] hash = sha256.ComputeHash(stream);
                    string currentHash = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                    return currentHash.Equals(expectedHash, StringComparison.OrdinalIgnoreCase);
                }
            }
        }

        public static string ComputeHash(string filePath)
        {
            if (!File.Exists(filePath)) return "";
            using (var sha256 = SHA256.Create())
            {
                using (var stream = File.OpenRead(filePath))
                {
                    byte[] hash = sha256.ComputeHash(stream);
                    return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                }
            }
        }
    }
}
