using System;
using System.IO;

public class Logger
{
    public static void Log(string message, string logFilePath)
    {
        Console.WriteLine(message);
        File.AppendAllText(logFilePath, message + "\n");
    }
    
}