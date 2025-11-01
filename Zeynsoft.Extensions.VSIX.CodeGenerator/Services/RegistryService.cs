using Microsoft.Win32;
using Zeynsoft.Extensions.VSIX.CodeGenerator.Constants;

namespace Zeynsoft.Extensions.VSIX.CodeGenerator.Services
{
    /// <summary>
    /// Provides methods to interact with the Windows Registry.
    /// </summary>
    public static class RegistryService
    {
        /// <summary>
        /// Writes a value to the specified registry key.
        /// </summary>
        /// <param name="valueName">The name of the value to be written.</param>
        /// <param name="value">The value to be written.</param>
        /// <param name="keyName">The name of the registry key. Defaults to AppConstants.keyNameSettings.</param>
        public static void WriteRegistryValue(string valueName, string value, string keyName = AppConstants.keyNameSettings)
        {
            try
            {
                using RegistryKey key = Registry.CurrentUser.CreateSubKey(keyName);
                key?.SetValue(valueName, value);
            }
            catch (Exception ex)
            {
                AlertService.Error(ex.Message);
            }
        }

        /// <summary>
        /// Reads a value from the specified registry key.
        /// </summary>
        /// <param name="valueName">The name of the value to be read.</param>
        /// <param name="keyName">The name of the registry key. Defaults to AppConstants.keyNameSettings.</param>
        /// <returns>The value read from the registry, or null if an error occurs.</returns>
        public static string ReadRegistryValue(string valueName, string keyName = AppConstants.keyNameSettings)
        {
            try
            {
                using RegistryKey key = Registry.CurrentUser.OpenSubKey(keyName);
                return key?.GetValue(valueName)?.ToString();
            }
            catch (Exception ex)
            {
                AlertService.Error(ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Deletes a value from the specified registry key.
        /// </summary>
        /// <param name="valueName">The name of the value to be deleted.</param>
        /// <param name="keyName">The name of the registry key. Defaults to AppConstants.keyNameSettings.</param>
        public static void DeleteRegistryValue(string valueName, string keyName = AppConstants.keyNameSettings)
        {
            try
            {
                using RegistryKey key = Registry.CurrentUser.OpenSubKey(keyName, true);
                key?.DeleteValue(valueName);
            }
            catch (Exception ex)
            {
                AlertService.Error(ex.Message);
            }
        }

        /// <summary>
        /// Deletes the specified registry key and all its subkeys.
        /// </summary>
        /// <param name="keyName">The name of the registry key to be deleted.</param>
        public static void DeleteRegistryKey(string keyName)
        {
            try
            {
                Registry.CurrentUser.DeleteSubKeyTree(keyName);
            }
            catch (Exception ex)
            {
                AlertService.Error(ex.Message);
            }
        }
    }
}
