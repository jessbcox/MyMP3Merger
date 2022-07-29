using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App
{
    public class IO
    {
        public static void Process(string[] args)
        {
            Download();
        }

        private static void Download()
        {
            string baseFileName = "Mistral's Kiss (Merry gentry 5)-{0}.mp3";

            for (int i = 0; i < 5; i++)
            {
                string fileName = string.Format(baseFileName, i.ToString("000"));
                string url = new Uri(Path.Combine("https://gateway.tokybook.asia/audio/mistrals-kiss-audiobook/1640924733361/", fileName)).AbsoluteUri;

                byte[] response = new System.Net.WebClient().DownloadData(url);

                File.WriteAllBytes(Path.Combine(@"F:\___New\Digital Download\_Merry Gentry\5 Mistral's Kiss", fileName), response);
            }
        }
    }
}
