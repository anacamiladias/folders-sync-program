using System;
using System.IO;

public class FolderSync
{
    private string sourcePath;
    private string replicaPath;
    private string logFilePath;


    public FolderSync(string sourcePath, string replicaPath, string logFilePath)
    {
       this.sourcePath = sourcePath;
       this.replicaPath = replicaPath;
       this.logFilePath = logFilePath; 
    }

    public void Sync()
    {
        try
        {
            if (!Directory.Exists(sourcePath))
            {
                Logger.Log("Error: The source folder does not exist. It must be created.", logFilePath);
                return;
            }
            
            if (!Directory.Exists(replicaPath))
            {
                Directory.CreateDirectory(replicaPath);
                Logger.Log("Created replica folder", logFilePath);
            }
            
            CopyUpdateContent.CopyUpdate(sourcePath, replicaPath, logFilePath);
            DeleteContent.Delete(sourcePath, replicaPath, logFilePath);
        }
        catch(Exception error)
        {
            Logger.Log("Error: " + error.Message, logFilePath);
        }
    }     
}