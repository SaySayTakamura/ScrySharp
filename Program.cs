using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using ScrySharp.Addons.Config;
using ScrySharp.Addons.Database;
using ScrySharp.Addons.Downloader;
using MiniServer.Server;
using Microsoft.AspNetCore.Http;

//For authentication reference
//https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/security?view=aspnetcore-11.0
namespace ScrySharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DisplayInfo();

            //Detects which runtime pipeline the program will run as
            //If the runtime argument is passed, it probably might docker so we run a totally different pipeline
            //Than if we don't pass the argument at all (runtime being null), which we simply run as dev environment
            var arg_list = Environment.GetCommandLineArgs().ToList();
            var runtime = arg_list.Find(x=> x.Contains("--runtime="));

            if(runtime != null)
            {     
                runtime = runtime.Replace("--runtime=", "").Trim();
                Console.WriteLine($"Runtime - {runtime}");
                var evars = GetEVARSet();
                
                if(evars != null)
                {
                    //Defines the Scryfall client class
                    ScryfallClient cl = new ScryfallClient();

                    //Pulls the bulk data from the Scryfall API and prepares it for processing
                    var blk = cl.GetBulkData(evars.BulkSet);
                    blk.Wait();
                    var dta = blk.Result;

                    //For some reason mongo doesn't like GUIDs so you need to set a custom serializer
                    if(evars.DatabaseDriver == "mongo")
                    {
                    BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
                    }


                    //Creates a database context
                    DatabaseContext dbc = new DatabaseContext(evars.DatabaseDriver, evars.DatabaseConnectionString);

                    //Process the bulk data
                    var BulkProcessTask = cl.ProcessBulkDownload(dta.JSONLDownloadURL, dbc);
                    BulkProcessTask.Wait();
                    var BulkProcess = BulkProcessTask.Result;

                    if(BulkProcess == true)
                    {

                        Console.WriteLine("Bulk Processing successfully completed, starting web-server");
                        IWebServer server = new IWebServer(true);
                        server.AddConnection(8080);

                        server.Build();

                        server.AddEndpoint(EndpointType.GET, "/", () => Results.Json(new { message = "Web Server running fine!"}));
                    }
                    else
                    {
                        Console.WriteLine("The Bulk Processing has finished with a failure, no files were created aside of the Database data.");
                        Console.WriteLine("Press any key to exit @w@");
                        Console.ReadLine();
                        Environment.Exit(1);
                    }
                }

            }
            else
            {
                Console.WriteLine("No runtime has been passed");
                Console.WriteLine("Press any key to exit @w@");
                Console.ReadLine();
                Environment.Exit(1);
            }

            

            /*
            //Sets the client that will connect with scryfall api
            //And pull bulk data from there
            //Might set a cron job later to check for occasional updates
            ScryfallClient client = new ScryfallClient();
            var bulk = client.GetBulkData(BulkType.Default);
            bulk.Wait();
            var data = bulk.Result;

            if(Enum.TryParse<BulkType>("default", true, out BulkType r))
            {
                Console.WriteLine($"Value - {r}");
                Console.ReadLine();
                Environment.Exit(1);
            }
            else
            {
                Environment.Exit(0);
            }

            //Dev only
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
            DatabaseContext dbContext = new DatabaseContext("mongo", "mongodb://ADMIN:1234@localhost:5000");
            //DatabaseContext dbContext = new DatabaseContext(evars.DatabaseDriver, evars.DatabaseConnectionString);

            client.ProcessBulkDownload(data.JSONLDownloadURL, dbContext).Wait();

            Console.ReadLine();
            */
        }

        static EVARSet? GetEVARSet()
        {
            try
            {          
                var dbd = Environment.GetEnvironmentVariable("DatabaseDriver");
                var cs = Environment.GetEnvironmentVariable("DatabaseConnectionString");
                var blkstring = Environment.GetEnvironmentVariable("BulkSet");
                var blkset = BulkType.All;


                //Checks if the database driver is missing from the EVAR list or is invalid
                if(dbd == null || (dbd != "mongo" && dbd != "postgres"))
                {
                    Console.WriteLine($"The 'DatabaseDriver' EVAR should not be null, choose between mongo and postgres\nThe following driver has been received - {dbd}");
                    throw new Exception("Invalid database driver");
                }

                //A composed connection string in case the connection string is null
                //We require three other variables for the system to compose a connection string automatically
                var ccs = "";
                if(cs == null)
                {
                    var DBHost = Environment.GetEnvironmentVariable("DatabaseHost");
                    var DBUser = Environment.GetEnvironmentVariable("DatabaseUser");
                    var DBPassword = Environment.GetEnvironmentVariable("DatabasePassword");
                    if(DBHost == null || DBUser == null || DBPassword == null)
                    {
                        Console.WriteLine("One or more required values to compose a database connection string are missing, in the absence of DatabaseConnectionString, you should pass DatabaseHost, DatabaseUser and DatabasePassword for the system to compose a connection string by itself");
                        throw new Exception("One or more Database* values are missing, check your deploy and try again");
                    }

                    //Maps the connection string according the selected Database Driver (dbd)
                    //Depends on dbd to work
                    if(dbd == "postgres")
                    {
                        ccs = $"host={DBHost};username={DBUser};password={DBPassword};";
                    }
                    else if (dbd == "mongo")
                    {
                        ccs = $"mongodb://{DBUser}:{DBPassword}@{DBHost};";
                    }
                    cs = ccs;
                }

                //Checks if the BulkSet variable is missing
                if(blkstring == null)
                {
                    Console.WriteLine("The EVAR 'BulkSet' is missing");
                    throw new Exception("Missing the BulkSet variable");
                }
                else
                {
                    //Tries to parse/map the variable on the specified type
                    //Throws exception if it can't
                    if(Enum.TryParse<BulkType>(blkstring, true, out BulkType blk))
                    {
                        blkset = blk;
                    }
                    else
                    {
                        Console.WriteLine($"Failed to map {blkstring} to one of the BulkType fields.");
                        throw new Exception("Invalid 'BulkSet' Selection");
                    }
                
                }

                var set = new EVARSet()
                {
                    DatabaseDriver = dbd,
                    DatabaseConnectionString = cs,
                    BulkSet = blkset
                };

                return set;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"[ENTRYPOINT][EVAR PARSER] - An error has occurred:\n {ex.ToString()}");
                Console.WriteLine("[ENTRYPOINT][EVAR PARSER] - If you're reading this, it means you've missed an evar\nor the passed evar name/value is invalid.");
                Environment.Exit(0);
            }
            return null;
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
