using System;
using System.Security.Cryptography;
using System.Text;

namespace ReplicateImageAI.Classes
{
    /// <summary>
    /// Protects secrets with Windows DPAPI (CurrentUser scope).
    /// No key is stored in source; data can only be decrypted by the same Windows user.
    /// </summary>
    internal static class EncryptionHelper
    {
        private static readonly byte[] entropy = Encoding.UTF8.GetBytes("ReplicateImageAI.Settings.v1");

        internal static string Encrypt(string plainText)
        {
            try
            {
                if (string.IsNullOrEmpty(plainText))
                    return string.Empty;
                byte[] data = Encoding.UTF8.GetBytes(plainText);
                byte[] protectedData = ProtectedData.Protect(data, entropy, DataProtectionScope.CurrentUser);
                return Convert.ToBase64String(protectedData);
            }
            catch (Exception ex)
            {
                TextLog.TextLogging($"Şifreleme hatası: {ex.Message}");
                return null;
            }
        }

        internal static string Decrypt(string cipherText)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cipherText))
                    return null;
                byte[] protectedData = Convert.FromBase64String(cipherText);
                byte[] data = ProtectedData.Unprotect(protectedData, entropy, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(data);
            }
            catch (Exception ex)
            {
                TextLog.TextLogging($"Şifre çözme hatası: {ex.Message}");
                return null;
            }
        }
    }
}
