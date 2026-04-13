using System;
using System.IO;

public static class CopyUpdateContent
{
    public static void CopyUpdate(string sourcePath, string replicaPath, string logFilePath)
    {
        string [] sourceFiles = Directory.GetFiles(sourcePath, "*", SearchOption.AllDirectories);

        foreach (string sourceFile in sourceFiles)
        {
            
            string sourceFileName = Path.GetFileName(sourceFile);

            if (sourceFileName.StartsWith("~$"))
                continue;

            string fileRelativePath = Path.GetRelativePath(sourcePath, sourceFile);
            string replicaFile = Path.Combine(replicaPath, fileRelativePath);

            string? replicaFileFolderDirectory = Path.GetDirectoryName(replicaFile);

            if (replicaFileFolderDirectory != null && !Directory.Exists(replicaFileFolderDirectory))
                {
                    Directory.CreateDirectory(replicaFileFolderDirectory);
                }

            
            if (!File.Exists(replicaFile))
            {
                File.Copy(sourceFile, replicaFile);
                Logger.Log("File Copied: " + replicaFile, logFilePath);
                continue;                
            }
            
            FileInfo sourceFileInfo = new FileInfo(sourceFile);
            FileInfo replicaFileInfo = new FileInfo(replicaFile);

            bool isDifferent = sourceFileInfo.Length != replicaFileInfo.Length ||
            sourceFileInfo.LastWriteTime != replicaFileInfo.LastWriteTime ||
            !FileContentComparer.HashFilesEqual(sourceFile, replicaFile);
            
            if (isDifferent)
            {
                File.Copy(sourceFile, replicaFile, true);
                Logger.Log("File updated: " + replicaFile, logFilePath);
            }  
            
        }
    }
}