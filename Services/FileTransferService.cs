using System.IO;
using System.Threading.Tasks;

namespace BlazorDesktopApp.Services
{
    public class FileTransferService
    {

        private readonly string sourceFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "C:\\Users\\IT OJT\\Desktop\\OJT Stuff\\.NET\\BlazorDesktopApp\\wwwroot\\storage");
        private readonly string destinationRoot = @"C:\Users\IT OJT\DC\ACCDocs\ACC - CIM Techsupport\20230627 - ACC Demo Project\Project Files\Schedule tool files\newProjectFolder";
        public async Task<string> CopyLatestXerFileAsync()
        {
            try
            {
                // Ensure source exists
                if (!Directory.Exists(sourceFolder))
                    return $"Source folder not found: {sourceFolder}";

                // Find the latest .xer file
                var latestFile = new DirectoryInfo(sourceFolder)
                    .GetFiles("*.xer")
                    .OrderByDescending(f => f.LastWriteTime)
                    .FirstOrDefault();

                if (latestFile == null)
                    return "No .xer files found in the source folder.";

                // Create destination folder named after the file (without .xer)
                string folderName = Path.GetFileNameWithoutExtension(latestFile.Name);
                string destinationFolder = Path.Combine(destinationRoot, folderName);
                Directory.CreateDirectory(destinationFolder);

                // Build destination path
                string destinationPath = Path.Combine(destinationFolder, latestFile.Name);

                // Copy the file to destination
                File.Copy(latestFile.FullName, destinationPath, overwrite: true);

                // Double-check the copied file exists
                if (File.Exists(destinationPath))
                {
                    // Delete the original file safely
                    File.Delete(latestFile.FullName);
                    return $"Copied '{latestFile.Name}' to '{destinationFolder}' and deleted from source.";
                }
                else
                {
                    return $"File copy failed — destination file not found after copy.";
                }
            }
            catch (Exception ex)
            {
                return $"Error during file copy/delete: {ex.Message}";
            }
        }

    }
}
