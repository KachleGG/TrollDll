using System.Diagnostics;
using System.Reflection;

namespace Application;

public static class Manager     
{
    public static void Run()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var tempFolder = Path.GetTempPath();
        
        // Extract and play sound
        var soundPath = Path.Combine(tempFolder, "sound.mp3");
        using (var soundStream = assembly.GetManifestResourceStream("Application.sound.mp3"))
        {
            if (soundStream == null)
                throw new InvalidOperationException("Embedded resource 'Application.sound.mp3' not found.");
            
            using var fileStream = File.Create(soundPath);
            soundStream.CopyTo(fileStream);
        }
        
        Process.Start(new ProcessStartInfo
        {
            FileName = soundPath,
            UseShellExecute = true
        });
        
        // Extract and show image
        var imagePath = Path.Combine(tempFolder, "image.jpg");
        using (var imageStream = assembly.GetManifestResourceStream("Application.image.jpg"))
        {
            if (imageStream == null)
                throw new InvalidOperationException("Embedded resource 'Application.image.jpg' not found.");
            
            using var fileStream = File.Create(imagePath);
            imageStream.CopyTo(fileStream);
        }
        
        Process.Start(new ProcessStartInfo
        {
            FileName = imagePath,
            UseShellExecute = true
        });
    }
}
