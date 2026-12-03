using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using ScrySharp.Addons.Config;
using ScrySharp.Addons.Database;
using ScrySharp.Addons.Downloader;


namespace ScrySharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DisplayInfo();
            var evars = GetEVARSet();

            //For some reason mongo doesn't like GUIDs so you need to set a custom serializer
            if(evars.DatabaseDriver == "mongo")
            {
                BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
            }

            //Sets the client that will connect with scryfall api
            //And pull bulk data from there
            //Might set a cron job later to check for occasional updates
            ScryfallClient client = new ScryfallClient();
            var bulk = client.GetBulkData(BulkType.Default);
            bulk.Wait();
            var data = bulk.Result;

            //DatabaseContext dbContext = new DatabaseContext(evars.DatabaseDriver, evars.DatabaseConnectionString);
            //Dev only
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
            DatabaseContext dbContext = new DatabaseContext("mongo", "mongodb://ADMIN:1234@localhost:5000");

            client.ProcessBulkDownload(data.JSONLDownloadURL, dbContext).Wait();

            Console.ReadLine();
        }

        static EVARSet GetEVARSet()
        {
            
            var set = new EVARSet()
            {
                DatabaseDriver = Environment.GetEnvironmentVariable("DatabaseDriver"),
                DatabaseConnectionString = Environment.GetEnvironmentVariable("DatabaseConnectionString"),
                BulkSet = Environment.GetEnvironmentVariable("BulkSet")
            };

            return set;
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
