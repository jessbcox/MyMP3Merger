using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static App.Extensions;

namespace App
{
  public class IO
  {
    public static void Process(string[] args)
    {
      string localPath = @"C:\Users\Jessica.cox\Downloads\Random\Synced to Google Drive\Crochet\Crochet Tops";
      string[] urls = { "https://defrenteparaomar.com/wp-content/04-diy/202110-crop-top-croche-3/05-crop-top-croche-3.jpg",
                        "https://defrenteparaomar.com/wp-content/04-diy/202110-crop-top-croche-3/06-crop-top-croche-3.jpg",
                        "https://defrenteparaomar.com/wp-content/04-diy/202110-crop-top-croche-3/07-crop-top-croche-3.jpg",
                        "https://defrenteparaomar.com/wp-content/04-diy/202110-crop-top-croche-3/08-crop-top-croche-3.jpg",
                        "https://defrenteparaomar.com/wp-content/04-diy/202110-crop-top-croche-3/09-crop-top-croche-3.jpg",
                        "https://defrenteparaomar.com/wp-content/04-diy/202110-crop-top-croche-3/12-crop-top-croche-3.jpg",
                        "https://defrenteparaomar.com/wp-content/04-diy/202110-crop-top-croche-3/13-crop-top-croche-3.jpg",
                        "https://defrenteparaomar.com/wp-content/04-diy/202110-crop-top-croche-3/14-crop-top-croche-3.jpg",
                        "https://defrenteparaomar.com/wp-content/04-diy/202110-crop-top-croche-3/15-crop-top-croche-3.jpg" };

      foreach (string url in urls)
        DownloadToLocal(localPath, url);
    }
    
    private static void DownloadToLocal(string localPath, string url)
    {
      Uri uri = new Uri(url) { };
      File.WriteAllBytes(Path.Combine(localPath.DirectoryCheck(), uri.Segments[uri.Segments.Length - 1]), Download(uri));
    }

    private static byte[] Download(Uri uri)
    {
      ServicePointManager.Expect100Continue = true;
      ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
      return new System.Net.WebClient().DownloadData(uri);
    }

    private static byte[] Download(string url)
    {
      ServicePointManager.Expect100Continue = true;
      ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

      return new System.Net.WebClient().DownloadData(url);
    }

    private static void Download()
    {
      string baseFileName = "Mistral's Kiss (Merry gentry 5)-{0}.mp3";

      for (int i = 0; i < 5; i++)
      {
        string fileName = string.Format(baseFileName, i.ToString("000"));
        string url = new Uri(Path.Combine("https://gateway.tokybook.asia/audio/mistrals-kiss-audiobook/1640924733361/", fileName)).AbsoluteUri;

        byte[] response = Download(url);

        File.WriteAllBytes(Path.Combine(@"F:\___New\Digital Download\_Merry Gentry\5 Mistral's Kiss", fileName), response);
      }
    }
  }
}
