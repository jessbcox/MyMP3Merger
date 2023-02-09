using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace App
{
  public class IO
  {
    public static void Process(string[] args)
    {
      string localPath = @"C:\Users\Jessica.cox\Downloads\Random\Synced to Google Drive\Crochet\Flower of Life Vest";
      string[] urls = { "https://i.etsystatic.com/12680811/r/il/36907c/1922925212/il_794xN.1922925212_3ec0.jpg",
                        "https://i.etsystatic.com/12680811/r/il/96b916/1970466593/il_794xN.1970466593_gniv.jpg",
                        "https://i.etsystatic.com/12680811/r/il/77eb60/1970466637/il_794xN.1970466637_fwt3.jpg",
                        "https://i.etsystatic.com/12680811/r/il/1de0da/1970466681/il_794xN.1970466681_6f7a.jpg",
                        "https://i.etsystatic.com/12680811/r/il/a6e3bc/1970466725/il_794xN.1970466725_9bjf.jpg",
                        "https://i.etsystatic.com/12680811/r/il/4cdea8/1922925436/il_794xN.1922925436_qz1k.jpg",
                        "https://i.etsystatic.com/12680811/r/il/6e0928/1970466813/il_794xN.1970466813_d943.jpg" };

      foreach (string url in urls)
        DownloadToLocal(localPath, url);
    }
    
    private static void DownloadToLocal(string localPath, string url)
    {
      Uri uri = new Uri(url) { };
      File.WriteAllBytes(Path.Combine(localPath, uri.Segments[uri.Segments.Length - 1]), Download(uri));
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
