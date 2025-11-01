using System.Linq;
using Zeynsoft.Extensions.VSIX.CodeGenerator.Constants;

namespace Zeynsoft.Extensions.VSIX.CodeGenerator.Services
{
    public static class ProfileService
    {
        /// <summary>
        /// Creates a new profile with the given name if it does not already exist.
        /// </summary>
        /// <param name="profileName">The name of the profile to create.</param>
        public static void CreateProfile(string profileName)
        {
            if (checkIfProfileExists(profileName))
            {
                return;
            }

            AddProfileNameToRegistry(profileName);
            RegistryService.WriteRegistryValue(AppConstants.registryProfileName, profileName, generateKeyName(profileName));
        }

        /// <summary>
        /// Saves the profile with the given details.
        /// </summary>
        /// <param name="profileName">The name of the profile.</param>
        /// <param name="applicationPath">The application path.</param>
        /// <param name="persistencePath">The persistence path.</param>
        /// <param name="apiPath">The API path.</param>
        /// <param name="dbContext">The database context.</param>
        /// <param name="_namespace">The namespace.</param>
        public static void SaveProfile(string profileName, string applicationPath, string persistencePath, string apiPath, string dbContext, string _namespace)
        {
            if (!checkIfProfileExists(profileName))
            {
                CreateProfile(profileName);
            }

            RegistryService.WriteRegistryValue(AppConstants.registryCurrentProfile, profileName);
            RegistryService.WriteRegistryValue(AppConstants.registryApplicationPath, applicationPath, generateKeyName(profileName));
            RegistryService.WriteRegistryValue(AppConstants.registryPersistencePath, persistencePath, generateKeyName(profileName));
            RegistryService.WriteRegistryValue(AppConstants.registryApiPath, apiPath, generateKeyName(profileName));
            RegistryService.WriteRegistryValue(AppConstants.registryDbContext, dbContext, generateKeyName(profileName));
            RegistryService.WriteRegistryValue(AppConstants.registryNamespace, _namespace, generateKeyName(profileName));
        }

        /// <summary>
        /// Loads the profile with the given name.
        /// </summary>
        /// <param name="profileName">The name of the profile to load.</param>
        public static void LoadProfile(string profileName)
        {
            if (!checkIfProfileExists(profileName))
            {
                return;
            }
            var applicationPath = RegistryService.ReadRegistryValue(AppConstants.registryApplicationPath, generateKeyName(profileName));
            var persistencePath = RegistryService.ReadRegistryValue(AppConstants.registryPersistencePath, generateKeyName(profileName));
            var apiPath = RegistryService.ReadRegistryValue(AppConstants.registryApiPath, generateKeyName(profileName));
            var dbContext = RegistryService.ReadRegistryValue(AppConstants.registryDbContext, generateKeyName(profileName));
            var _namespace = RegistryService.ReadRegistryValue(AppConstants.registryNamespace, generateKeyName(profileName));

            RegistryService.WriteRegistryValue(AppConstants.registryCurrentProfile, profileName);
            RegistryService.WriteRegistryValue(AppConstants.registryApplicationPath, applicationPath);
            RegistryService.WriteRegistryValue(AppConstants.registryPersistencePath, persistencePath);
            RegistryService.WriteRegistryValue(AppConstants.registryApiPath, apiPath);
            RegistryService.WriteRegistryValue(AppConstants.registryDbContext, dbContext);
            RegistryService.WriteRegistryValue(AppConstants.registryNamespace, _namespace);
        }

        /// <summary>
        /// Gets the names of all profiles.
        /// </summary>
        /// <returns>An array of profile names.</returns>
        public static string[] GetProfileNames()
        {
            var profileNames = RegistryService.ReadRegistryValue(AppConstants.registryProfileNames);
            return profileNames?.Split(',');
        }

        /// <summary>
        /// Deletes the profile with the given name.
        /// </summary>
        /// <param name="profileName">The name of the profile to delete.</param>
        public static void DeleteProfile(string profileName)
        {
            if (!checkIfProfileExists(profileName))
            {
                return;
            }

            RegistryService.DeleteRegistryKey(generateKeyName(profileName));
            var currentProfileNames = RegistryService.ReadRegistryValue(AppConstants.registryProfileNames);
            currentProfileNames = currentProfileNames?.Replace($",{profileName}", "").Replace($"{profileName},", "").Replace(profileName, "");
            RegistryService.WriteRegistryValue(AppConstants.registryProfileNames, currentProfileNames);
        }

        /// <summary>
        /// Generates a key name for the profile.
        /// </summary>
        /// <param name="profilName">The name of the profile.</param>
        /// <returns>The generated key name.</returns>
        private static string generateKeyName(string profilName)
        {
            return AppConstants.keyNameProfile + profilName.Replace(" ", "").Trim().ToLower();
        }

        /// <summary>
        /// Adds the profile name to the registry.
        /// </summary>
        /// <param name="profileName">The name of the profile to add.</param>
        private static void AddProfileNameToRegistry(string profileName)
        {
            if (string.IsNullOrEmpty(profileName))
            {
                return;
            }

            var currentProfileNames = RegistryService.ReadRegistryValue(AppConstants.registryProfileNames);
            currentProfileNames = string.IsNullOrEmpty(currentProfileNames) ? profileName : $"{currentProfileNames},{profileName}";
            RegistryService.WriteRegistryValue(AppConstants.registryProfileNames, currentProfileNames);
        }

        /// <summary>
        /// Checks if a profile with the given name exists.
        /// </summary>
        /// <param name="profileName">The name of the profile to check.</param>
        /// <returns>True if the profile exists, otherwise false.</returns>
        private static bool checkIfProfileExists(string profileName)
        {
            var profileNames = GetProfileNames();
            return profileNames != null && profileNames.Contains(profileName);
        }
    }
}
