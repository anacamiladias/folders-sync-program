using System;
using System.IO;

public static class DeleteContent
{
    public static void Delete(string sourcePath, string replicaPath, string logFilePath)
    {
        string [] replicaFiles = Directory.GetFiles(replicaPath, "*.*", SearchOption.AllDirectories);

        foreach(string replicaFile in replicaFiles)
        {
            string fileName = Path.GetFileName(replicaFile);
            string fileRelativePath = Path.GetRelativePath(replicaPath, replicaFile);
            string sourceFile = Path.Combine(sourcePath, fileRelativePath);
            
            if (!File.Exists(sourceFile))
            {
                File.Delete(replicaFile);
                Logger.Log("File deleted: " + fileName, logFilePath);
                
            }
        }
        string [] replicaDirectories = Directory.GetDirectories(replicaPath, "*", SearchOption.AllDirectories);

        Array.Reverse(replicaDirectories);

        foreach(string currentDirectory in replicaDirectories)
        {
            string fileRelativePath = Path.GetRelativePath(replicaPath, currentDirectory);
            string sourceDirectory = Path.Combine(sourcePath, fileRelativePath);
                        
            if (!Directory.Exists(sourceDirectory))
            {
                Directory.Delete(currentDirectory, true);
                Logger.Log("Directory deleted: " + currentDirectory, logFilePath);
                
            }
        }
        
    }
}