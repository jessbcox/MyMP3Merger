using System;
using System.IO;

namespace App
{
    public class iTunes
    {
        private static string _FolderPath;
        private static string _FolderName;
        private static string _BackupPath = @"G:\";
        private static string _DeleteMePath = @"D:\DeleteMe";

        public static void Process(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Enter Folder Path:");
                _FolderPath = Console.ReadLine().Replace("\"", "");

                FileInfo fi = new FileInfo(_FolderPath);
                _FolderName = fi.Name;

                ProcessFolder("");

                Console.WriteLine("Finished!");

                Console.ReadLine();
            }
        }

        private static void ProcessFolder(string relativePath)
        {
            Console.WriteLine($"Processing {Path.Combine(_FolderPath, relativePath)}");
            DirectoryInfo di = new DirectoryInfo(Path.Combine(_FolderPath, relativePath));
            DirectoryInfo[] dis = di.GetDirectories();

            foreach (DirectoryInfo di2 in dis)
                ProcessFolder(Path.Combine(relativePath, di2.Name));

            FileInfo[] fis = di.GetFiles();

            foreach (FileInfo fi in fis)
            {
                FileInfo backupFile = new FileInfo(Path.Combine(_BackupPath, _FolderName, relativePath, fi.Name));

                if (backupFile.Exists && fi.LastWriteTime == backupFile.LastWriteTime)
                    fi.MoveTo(CreateDirectory(Path.Combine(_DeleteMePath, _FolderName, relativePath, fi.Name)));
            }

            di.Refresh();

            if (IsEmpty(di))
                di.Delete();
        }

        public static void Process2(string[] args)
        {
            ProcessFolder2(new DirectoryInfo(@"D:\Music\iTunes\iTunes Media\Music"));
        }

        private static void ProcessFolder2(DirectoryInfo di)
        {
            Console.WriteLine($"Processing {di.FullName}");
            DirectoryInfo[] dis = di.GetDirectories();

            foreach (DirectoryInfo di2 in dis)
                ProcessFolder2(di2);

            if (IsEmpty(di))
                di.Delete();
        }

        private static string CreateDirectory(string path)
        {
            FileInfo fi = new FileInfo(path);

            if (!fi.Directory.Exists)
                fi.Directory.Create();

            return path;
        }

        private static bool IsEmpty(DirectoryInfo di)
        {
            DirectoryInfo[] dis = di.GetDirectories();
            FileInfo[] fis = di.GetFiles();

            if (dis.Length == 0 && fis.Length == 0)
                return true;

            return false;
        }
    }
}
