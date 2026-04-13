using System;
using System.IO;
using System.Security.Cryptography;

public class FileContentComparer
{
    public static bool HashFilesEqual(string fileSource, string fileReplica)
    {
       MD5 md5Hash = MD5.Create();

       byte[] sourceHash = md5Hash.ComputeHash(File.ReadAllBytes(fileSource));
       byte[] replicaHash = md5Hash.ComputeHash(File.ReadAllBytes(fileReplica));

       for (int i=0; i < sourceHash.Length; i++)
        {
            if (sourceHash[i] != replicaHash[i])
            return false;
        }
        return true;
    }  
}
