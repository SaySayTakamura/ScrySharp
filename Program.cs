using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using Newtonsoft.Json;
using ScrySharp.Addons.Database;
using ScrySharp.Addons.Downloader;
using ScrySharp.Addons.TypeDefs;
using System.Diagnostics;

namespace ScrySharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DisplayInfo();

            //Downloads data and process it into the database
            ScryfallClient client = new ScryfallClient();
            var all = client.GetBulkData(BulkType.Default);
            all.Wait();
            var data = all.Result;


            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

            DatabaseContext dbContext = new DatabaseContext("mongo", "mongodb://ADMIN:1234@localhost:5000");

            client.ProcessBulkDownload(data.JSONLDownloadURL, dbContext).Wait();

            Console.ReadLine();
        }
        //Displays application info
        static void DisplayInfo()
        {
            Console.WriteLine($"User - {Environment.UserName}");
            Console.WriteLine($"User - {Environment.CurrentDirectory}");
            Console.WriteLine($"User - {Environment.MachineName}");

            //Based on:
            //Link: https://stackoverflow.com/questions/105031/how-do-you-get-total-amount-of-ram-the-computer-has
            Console.WriteLine($"User - {BytesToString(Environment.WorkingSet)}/{BytesToString(GC.GetGCMemoryInfo().TotalAvailableMemoryBytes)}");
            Console.WriteLine($"User - {Environment.ProcessorCount}");
        }
        //Taken from:
        //https://stackoverflow.com/questions/25758281/how-to-determine-if-size-is-kb-mb-gb-tb-in-progress-bar
        private static string BytesToString(long byteCount)
        {
            string[] suf = { "B", "KB", "MB", "GB", "TB", "PB", "EB" }; //Longs run out around EB
            if (byteCount == 0)
                return "0" + suf[0];
            long bytes = Math.Abs(byteCount);
            int place = Convert.ToInt32(Math.Floor(Math.Log(bytes, 1024)));
            double num = Math.Round(bytes / Math.Pow(1024, place), 1);
            return (Math.Sign(byteCount) * num).ToString() + suf[place];
        }
        //Docker Functions
        static void OutputEnvVars()
        {
            Environment.GetEnvironmentVariable("");

        }
    }
}
