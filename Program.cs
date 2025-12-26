using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Course20_Task.Run
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Task Download1 = Task.Run(() => DownloadFile("File1.zip"));

            Task Download2 = Task.Run(() => DownloadFile("File2.zip"));


            await Task.WhenAll(Download1, Download2);


            Console.WriteLine("Main method complete. Press Enter to exit.");

        }

        public static void DownloadFile(string FileName)
        {
            Console.WriteLine("Downloading file: " + FileName);
            Thread.Sleep(5000); // Simulate time taken to download
            Console.WriteLine("Download complete: " + FileName);
        }

    }
}
