using System;
namespace Packman.Services;
using System.IO;
public class FileService
{
    
    private readonly string basePath;

    public FileService()
    {
        basePath = AppContext.BaseDirectory;
    }

    public string GetRelativePath(string relativeFile)
    {
        return Path.Combine(basePath, relativeFile);
    }

    public string ReadFile(string relativeFile)
    {   
        string path = GetRelativePath(relativeFile);
        if (!File.Exists(path))
        {
            File.WriteAllText(path, string.Empty);
            return ReadFile(relativeFile);
           
        }
        
        return File.ReadAllText(path);
    }

    public void WriteFile(string relativeFile, string content)
    {
        var path = GetRelativePath(relativeFile);
        File.WriteAllText(path, content);
    }


}