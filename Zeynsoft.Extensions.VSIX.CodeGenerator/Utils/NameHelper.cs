namespace Zeynsoft.Extensions.VSIX.CodeGenerator.Utils
{
    /// <summary>
    /// Provides helper methods for name transformations.
    /// </summary>
    public static class NameHelper
    {
        /// <summary>
        /// Changes a singular file name to its plural form.
        /// </summary>
        /// <param name="fileName">The singular file name to be transformed.</param>
        /// <returns>The plural form of the file name.</returns>
        public static string ChangeToMultipleName(string fileName)
        {
            char[] fileNameLetters = fileName.ToCharArray();
            string lastLetter = fileNameLetters[fileNameLetters.Length - 1].ToString();

            string newLastLetter = "";
            if (lastLetter == "s")
                newLastLetter = "es";
            else if (lastLetter == "y")
                newLastLetter = "ies";
            else
                newLastLetter = lastLetter + "s";

            string newFileName = $"{fileName.Substring(0, fileNameLetters.Length - 1)}{newLastLetter}";
            return newFileName;
        }
    }
}
