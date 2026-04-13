using System;
using System.Threading.Tasks;

namespace FolderSyncProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length<4)
            {
                Console.WriteLine("You must provide 4 arguments: the source folder path, the replica folder path, the time (in seconds) for the program run and the log file path");
                return;            
            }
            string sourcePath = args [0];
            string replicaPath = args [1];
            int loopTime = int.Parse(args [2]);
            string logFilePath = args [3];
            Console.WriteLine("Source Folder Path: " + sourcePath);
            Console.WriteLine("Replica Folder Path: " + replicaPath);
            Console.WriteLine("Time: " + loopTime);
            Console.WriteLine("Log File Path: " + logFilePath);

            var syncFolders = new FolderSync(sourcePath, replicaPath, logFilePath);

            LoopHelper.LoopRun(loopTime,() =>
            {
                Console.WriteLine("Folder Sync started...");

                syncFolders.Sync();

                Console.WriteLine("Waiting for a new sync...");
                
            });


        }
    }
}
