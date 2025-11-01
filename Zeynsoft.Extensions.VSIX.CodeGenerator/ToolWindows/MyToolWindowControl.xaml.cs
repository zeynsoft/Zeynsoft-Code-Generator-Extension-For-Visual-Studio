using System.Windows.Controls;
using Zeynsoft.Extensions.VSIX.CodeGenerator.Constants;
using Zeynsoft.Extensions.VSIX.CodeGenerator.Services;

namespace Zeynsoft.Extensions.VSIX.CodeGenerator
{
    /// <summary>
    /// Interaction logic for MyToolWindowControl.xaml.
    /// </summary>
    public partial class MyToolWindowControl : UserControl
    {
        private string selectedProfileName;

        /// <summary>
        /// Initializes a new instance of the <see cref="MyToolWindowControl"/> class.
        /// </summary>
        public MyToolWindowControl()
        {
            InitializeComponent();
            GetProfiles();
            ReadRegistryValues();

            logConsole.AppendText($"[{DateTime.Now}] Add this comment to ServiceRegistration.cs from Persistence");
            logConsole.AppendText($"\n[{DateTime.Now}] {AppConstants.placeHolderServiceRegistiration}");
            logConsole.AppendText($"\n[{DateTime.Now}] Logger initialized...");
            logConsole.ScrollToEnd();
        }

        /// <summary>
        /// Reads values from the registry and sets the corresponding text boxes.
        /// </summary>
        private void ReadRegistryValues()
        {
            tbApplication.Text = RegistryService.ReadRegistryValue(AppConstants.registryApplicationPath);
            tbPersistence.Text = RegistryService.ReadRegistryValue(AppConstants.registryPersistencePath);
            tbApi.Text = RegistryService.ReadRegistryValue(AppConstants.registryApiPath);
            tbDbContext.Text = RegistryService.ReadRegistryValue(AppConstants.registryDbContext);
            tbNamespace.Text = RegistryService.ReadRegistryValue(AppConstants.registryNamespace);
        }

        /// <summary>
        /// Logs a message to the log console.
        /// </summary>
        /// <param name="message">The message to log.</param>
        private void Logger(string message)
        {
            logConsole.AppendText("\r\n" + $"[{DateTime.Now}] {message}");
            logConsole.ScrollToEnd();
        }

        /// <summary>
        /// Gets the profile title.
        /// </summary>
        /// <param name="profileName">The profile name.</param>
        /// <returns>The profile title.</returns>
        private static string GetProfileTitle(string profileName) => "Profile: " + profileName;

        /// <summary>
        /// Loads the specified profile.
        /// </summary>
        /// <param name="profileName">The name of the profile to load.</param>
        private void LoadProfile(string profileName)
        {
            if (string.IsNullOrEmpty(profileName))
                return;

            lbProfileTitle.Content = GetProfileTitle(profileName);
            ProfileService.LoadProfile(profileName);

            tbProfileName.Text = profileName;
            ReadRegistryValues();
        }

        /// <summary>
        /// Gets the list of profiles and populates the profile list.
        /// </summary>
        private void GetProfiles()
        {
            listProfiles.Items.Clear();

            var profileNames = ProfileService.GetProfileNames();
            if (profileNames != null)
            {
                foreach (var profileName in profileNames)
                {
                    listProfiles.Items.Add(profileName);
                }
            }
        }

        /// <summary>
        /// Checks if a profile is selected.
        /// </summary>
        /// <returns>True if a profile is selected, otherwise false.</returns>
        private bool ChekIfProfileSelected()
        {
            if (!string.IsNullOrEmpty(selectedProfileName))
                return true;

            AlertService.Warning("Please select a profile!");
            return false;
        }

        /// <summary>
        /// Handles the click event of the save button.
        /// </summary>
        private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            try
            {
                RegistryService.WriteRegistryValue(AppConstants.registryApplicationPath, tbApplication.Text.Trim());
                RegistryService.WriteRegistryValue(AppConstants.registryPersistencePath, tbPersistence.Text.Trim());
                RegistryService.WriteRegistryValue(AppConstants.registryApiPath, tbApi.Text.Trim());
                RegistryService.WriteRegistryValue(AppConstants.registryDbContext, tbDbContext.Text.Trim());
                RegistryService.WriteRegistryValue(AppConstants.registryNamespace, tbNamespace.Text.Trim());

                AlertService.Success("Saved Successfully!", "Saved!");
            }
            catch (Exception ex)
            {
                AlertService.Error(ex.Message);
            }
        }

        /// <summary>
        /// Handles the text changed event of the text boxes.
        /// </summary>
        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        /// <summary>
        /// Handles the checked event of the chkAll checkbox.
        /// </summary>
        private void chkAll_Checked(object sender, System.Windows.RoutedEventArgs e)
        {
            chkDTOs.IsChecked = chkAll.IsChecked;
            chkServiceInterface.IsChecked = chkAll.IsChecked;
            chkService.IsChecked = chkAll.IsChecked;
            chkController.IsChecked = chkAll.IsChecked;
            chkServiceRegistration.IsChecked = chkAll.IsChecked;
        }

        /// <summary>
        /// Handles the click event of the profile save button.
        /// </summary>
        private void btnProfileSave_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            ProfileService.CreateProfile(tbProfileName.Text.Trim());
            GetProfiles();
            Logger($"Profile {tbProfileName.Text.Trim()} Created Successfully!");
        }

        /// <summary>
        /// Handles the click event of the save profile button.
        /// </summary>
        private void Button_Click_1(object sender, System.Windows.RoutedEventArgs e)
        {
            if (!ChekIfProfileSelected())
            {
                return;
            }

            ProfileService.SaveProfile(selectedProfileName,
                tbApplication.Text.Trim(),
                tbPersistence.Text.Trim(),
                tbApi.Text.Trim(),
                tbDbContext.Text.Trim(),
                tbNamespace.Text.Trim());

            AlertService.Success("Profile Saved Successfully!", "Saved!");
        }

        /// <summary>
        /// Handles the selection changed event of the profile list.
        /// </summary>
        private void listProfiles_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            try
            {
                selectedProfileName = listProfiles?.SelectedItem?.ToString();
                tbProfileName.Text = selectedProfileName;
            }
            catch (Exception ex)
            {
                AlertService.Error(ex.Message);
            }
        }

        /// <summary>
        /// Handles the click event of the delete profile button.
        /// </summary>
        private void Button_Click_2(object sender, System.Windows.RoutedEventArgs e)
        {
            if (!ChekIfProfileSelected())
            {
                return;
            }

            ProfileService.DeleteProfile(selectedProfileName);
            GetProfiles();
        }

        /// <summary>
        /// Handles the click event of the load profile button.
        /// </summary>
        private void btnLoadByProfile_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            if (!ChekIfProfileSelected())
            {
                return;
            }

            LoadProfile(selectedProfileName);
            Logger($"Profile {selectedProfileName} Loaded Successfully!");
            AlertService.Success("Profile Loaded Successfully!", "Loaded!");
        }

        /// <summary>
        /// Handles the click event of the generate button.
        /// </summary>
        private void btnGenerate_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            const string warningMessage = "File exist or an error occurred.";

            if (string.IsNullOrEmpty(tbApplication.Text)
                || string.IsNullOrEmpty(tbPersistence.Text)
                || string.IsNullOrEmpty(tbApi.Text)
                || string.IsNullOrEmpty(tbNamespace.Text)
                || string.IsNullOrEmpty(tbEntity.Text))
            {
                AlertService.Error("Please fill all fields!");
                return;
            }

            if (chkDTOs.IsChecked == true)
            {
                if (!CodeGeneratorService.GenerateDtoCode(
                    path: tbApplication.Text.Trim(),
                    _namespace: GetSafe(tbNamespace.Text),
                    entity: GetSafe(tbEntity.Text)))
                    AlertService.Warning(warningMessage);
                else
                    Logger("DTOs Generated Successfully!");
            }

            if (chkServiceInterface.IsChecked == true)
            {
                if (!CodeGeneratorService.GenerateServiceInterfaceCode(
                    path: tbApplication.Text.Trim(),
                    _namespace: GetSafe(tbNamespace.Text),
                    entity: GetSafe(tbEntity.Text)))
                    AlertService.Warning(warningMessage);
                else
                    Logger("Service Interface Generated Successfully!");
            }

            if (chkService.IsChecked == true)
            {
                if (!CodeGeneratorService.GenerateServiceCode(
                    path: tbPersistence.Text,
                    _namespace: GetSafe(tbNamespace.Text),
                    entity: GetSafe(tbEntity.Text),
                    dbContext: GetSafe(tbDbContext.Text)))
                    AlertService.Warning(warningMessage);
                else
                    Logger("Service Generated Successfully!");
            }

            if (chkServiceRegistration.IsChecked == true)
            {
                if (!CodeGeneratorService.GenerateServiceRegistrationCode(
                   path: tbPersistence.Text,
                   _namespace: GetSafe(tbNamespace.Text),
                   entity: GetSafe(tbEntity.Text)))
                    AlertService.Warning(warningMessage);
                else
                    Logger("Service Registration Generated Successfully!");
            }

            if (chkController.IsChecked == true)
            {
                if (!CodeGeneratorService.GenerateControllerCode(
                    path: tbApi.Text,
                    _namespace: GetSafe(tbNamespace.Text),
                    entity: GetSafe(tbEntity.Text)))
                    AlertService.Warning(warningMessage);
                else
                    Logger("Controller Generated Successfully!");
            }
        }

        /// <summary>
        /// Gets a safe string by trimming and removing spaces.
        /// </summary>
        /// <param name="text">The string to process.</param>
        /// <returns>The processed string.</returns>
        private static string GetSafe(string text) => text.Trim().Replace(" ", "");
    }
}