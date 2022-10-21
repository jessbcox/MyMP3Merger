using System;
using System.Drawing;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PictureStuff
{
  internal class Program
  {
    static void Main(string[] args)
    {
      string pathDrive = @"C:\Users\Jessica.cox\Downloads\Random\Synced to Google Drive\Honeymoon photos\Files\From Drive";
      DirectoryInfo diDrive = new DirectoryInfo(pathDrive);
      List<FileInfo> fisDrive = diDrive.GetFiles("*.jpg", SearchOption.AllDirectories).ToList();

      string pathPhotos = @"C:\Users\Jessica.cox\Downloads\Random\Synced to Google Drive\Honeymoon photos\Files\From Photos\Dups";
      DirectoryInfo diPhotos = new DirectoryInfo(pathPhotos);
      List<FileInfo> fisPhotos = diPhotos.GetFiles("*.jpg", SearchOption.AllDirectories).OrderBy(x => x.Name).ToList();

      {
        //Move files with the same name
        //foreach(FileInfo fi in fisPhotos)
        //{
        //  FileInfo fiDrive = fisDrive.FirstOrDefault(x => x.Name == fi.Name);

        //  if (fiDrive != null)
        //    fi.MoveTo(Path.Combine(pathPhotos, "Dups", fi.Name));
        //}
      }

      foreach (FileInfo fi in fisPhotos)
      {
        FileInfo fiDrive = fisDrive.FirstOrDefault(x => x.Name == fi.Name);
        //FileInfo fiDrive = fisDrive.Skip(1).First();

        if (fiDrive != null)
        {
          //string pathResults = Path.Combine(pathPhotos, "Dups2", fi.Name.Replace(fi.Extension, ""));
          //DirectoryInfo diResults = new DirectoryInfo(pathResults);

          //if (!diResults.Exists)
          //  diResults.Create();

          bool flag = false;
          string img1_ref, img2_ref;
          int count1 = 0, count2 = 0;
          Bitmap img1 = new Bitmap(fiDrive.FullName);
          Bitmap img2 = new Bitmap(fi.FullName);

          if (img1.Width == img2.Width && img1.Height == img2.Height)
          {
            for (int i = 0; i < img1.Width; i++)
            {
              for (int j = 0; j < img1.Height; j++)
              {
                img1_ref = img1.GetPixel(i, j).ToString();
                img2_ref = img2.GetPixel(i, j).ToString();
                if (img1_ref != img2_ref)
                {
                  count2++;
                  flag = false;
                  break;
                }
                count1++;
              }
            }
            if (flag == false)
              Console.WriteLine("Sorry, Images are not same , " + count2 + " wrong pixels found");
            else
              Console.WriteLine(" Images are same , " + count1 + " same pixels found and " + count2 + " wrong pixels found");
          }
          else
            Console.WriteLine("can not compare this images");

          //fi.MoveTo(Path.Combine(pathResults, fi.Name));
        }
      }

      return;
    }
  }
}
