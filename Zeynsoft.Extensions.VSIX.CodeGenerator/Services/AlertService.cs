namespace Zeynsoft.Extensions.VSIX.CodeGenerator.Services
{
    /// <summary>
    /// Provides methods to display alert messages to the user.
    /// </summary>
    public static class AlertService
    {
        /// <summary>
        /// Displays an error message to the user.
        /// </summary>
        /// <param name="message">The error message to display.</param>
        /// <param name="title">The title of the error message box. Defaults to "Error!".</param>
        public static void Error(string message, string title = "Error!")
        {
            System.Windows.MessageBox.Show(message, title, System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }

        /// <summary>
        /// Displays a warning message to the user.
        /// </summary>
        /// <param name="message">The warning message to display.</param>
        /// <param name="title">The title of the warning message box. Defaults to "Warning!".</param>
        public static void Warning(string message, string title = "Warning!")
        {
            System.Windows.MessageBox.Show(message, title, System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
        }

        /// <summary>
        /// Displays a success message to the user.
        /// </summary>
        /// <param name="message">The success message to display.</param>
        /// <param name="title">The title of the success message box. Defaults to "Success!".</param>
        public static void Success(string message, string title = "Success!")
        {
            System.Windows.MessageBox.Show(message, title, System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }
    }
}
