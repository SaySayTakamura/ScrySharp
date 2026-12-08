
using System.IO.Compression;
using Newtonsoft.Json;
using ScrySharp.Addons.Database;
using ScrySharp.Addons.TypeDefs;

namespace ScrySharp.Addons.Downloader
{

    /// <summary>
    /// Types of Bulk-Data available on
    /// https://scryfall.com/docs/api/bulk-data
    /// 
    /// Use those with the ConvertType function
    /// </summary>
    public enum BulkType
    {

        Oracle = 0,

        Unique,

        Default,

        All,

        Rulings,

        ArtTags,
        OracleTags

    }

    public class SetQueueEntry
    {
        public string SetCode { get; set; } = string.Empty;
        public Uri SetSearchURI { get; set; } = new Uri("about:blank");

        public SetQueueEntry()
        {
            
        }
    }

    public class ScryfallClient
    {
        //Base Scryfall API URL
        //Such as https://api.scryfall.com/cards/
        private string BaseURL { get;set; } = string.Empty;

        //Base HTTP client for connection with the API
        //Re-usable
        private HttpClient BaseClient { get; set; }

        //Countdown Seconds before proceeding into the next iteration
        //Used in the ProcessBulkDownload function
        private int CountdownSecs { get; set; } = 10;

        //Converts the BulkType into a valid string type to be used with
        //https://scryfall.com/docs/api/bulk-data/type
        public static string ConvertType(BulkType type)
        {
            switch (type)
            {
                case BulkType.Oracle:
                return "oracle_cards";
                case BulkType.Unique:
                return "unique_artwork";
                case BulkType.Default:
                return "default_cards";
                case BulkType.All:
                return "all_cards";
                case BulkType.Rulings:
                return "rulings";
                case BulkType.ArtTags:
                return "art_tags";
                case BulkType.OracleTags:
                return "oracle_tags";
                default:
                return "Error";
            }
        }

        //Constructor
        public ScryfallClient()
        {
            //Sets the base url for scryfall api
            BaseURL = "https://api.scryfall.com";
            //Sets the base http client for this instance
            BaseClient = new HttpClient();
            BaseClient.DefaultRequestHeaders.Add("User-Agent", "Takamura Laboratories - Prototype 033 - ScrySharp/0.25a - Automated Local Mirror");
            BaseClient.DefaultRequestHeaders.Add("Accept", "application/json;q=0.9,*/*;q=0.8");
            BaseClient.BaseAddress = new Uri(BaseURL);
        }

        //Cards
        public async Task<Card?> GetCard(Guid id)
        {
            try
            {
                var response = await BaseClient.GetAsync($"/cards/{id}"); 
                var code = response.StatusCode;
                var stream = await response.Content.ReadAsStreamAsync();

                if((int)code == 200)
                {
                    using(StreamReader rdr = new StreamReader(stream))
                    {
                        string raw_content = rdr.ReadToEnd();
                        var data = JsonConvert.DeserializeObject<Card>(raw_content);
                        return data;
                    }
                }
                else
                {
                    Console.WriteLine($"[GET][CARD] - The Scryfall API has return a non-200 code, this function call will return null.\nStatus Code - {(int)code}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error has occurred\nError:\n{ex}");
            }
            return null; 
        }
        public async Task<Card?> GetCard(string name)
        {
            try
            {
                var response = await BaseClient.GetAsync($"/cards/named?exact={name}"); 
                var code = response.StatusCode;
                var stream = await response.Content.ReadAsStreamAsync();

                if((int)code == 200)
                {
                    using(StreamReader rdr = new StreamReader(stream))
                    {
                        string raw_content = rdr.ReadToEnd();
                        var data = JsonConvert.DeserializeObject<Card>(raw_content);
                        return data;
                    }
                }
                else
                {
                    Console.WriteLine($"[GET][CARD] - The Scryfall API has return a non-200 code, this function call will return null.\nStatus Code - {(int)code}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error has occurred\nError:\n{ex}");
            }
            return null; 
        }
        
        //Sets
        public async Task<Set?> GetSet(string cde)
        {
            try
            {
                var response = await BaseClient.GetAsync($"/sets/{cde}"); 
                var code = response.StatusCode;
                var stream = await response.Content.ReadAsStreamAsync();

                if((int)code == 200)
                {
                    using(StreamReader rdr = new StreamReader(stream))
                    {
                        string raw_content = rdr.ReadToEnd();
                        var data = JsonConvert.DeserializeObject<Set>(raw_content);
                        return data;
                    }
                }
                else
                {
                    Console.WriteLine($"[GET][SET] - The Scryfall API has return a non-200 code, this function call will return null.\nStatus Code - {(int)code}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error has occurred\nError:\n{ex}");
            }
            return null; 
        }
        public async Task<Set?> GetSet(Guid id)
        {
            try
            {
                var response = await BaseClient.GetAsync($"/sets/{id}"); 
                var code = response.StatusCode;
                var stream = await response.Content.ReadAsStreamAsync();

                if((int)code == 200)
                {
                    using(StreamReader rdr = new StreamReader(stream))
                    {
                        string raw_content = rdr.ReadToEnd();
                        var data = JsonConvert.DeserializeObject<Set>(raw_content);
                        return data;
                    }
                }
                else
                {
                    Console.WriteLine($"[GET][SET] - The Scryfall API has return a non-200 code, this function call will return null.\nStatus Code - {(int)code}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error has occurred\nError:\n{ex}");
            }
            return null; 
        }

        //Bulk Data
        public async Task<BulkData?> GetBulkData(BulkType type)
        {
            try
            {
                var response = await BaseClient.GetAsync($"/bulk-data/{ConvertType(type)}"); 
                var code = response.StatusCode;
                var stream = await response.Content.ReadAsStreamAsync();

                if((int)code == 200)
                {
                    using(StreamReader rdr = new StreamReader(stream))
                    {
                        string raw_content = rdr.ReadToEnd();
                        var data = JsonConvert.DeserializeObject<BulkData>(raw_content);
                        return data;
                    }
                }
                else
                {
                    Console.WriteLine($"[GET][BULK] - The Scryfall API has return a non-200 code, this function call will return null.\nStatus Code - {(int)code}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error has occurred\nError:\n{ex}");
            }
            return null; 
        }

        //Todo: Separate the Set and Card process
        //Even if it makes it sequencial
        public async Task<bool> ProcessBulkDownload(Uri url, DatabaseContext context)
        {
            var set_queue = new List<SetQueueEntry>();
            try
            {
                //Streams the file
                //var response = await BaseClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead); 

                //Downloads the file before processing it
                var response = await BaseClient.GetAsync(url); 
                var code = response.StatusCode;

                Console.WriteLine("Processing cards from the Bulk-Data");
                if((int)code == 200)
                {
                    //Only streams and decompress data if code 200
                    using Stream input = await response.Content.ReadAsStreamAsync();
                    using GZipStream data = new GZipStream(input, CompressionMode.Decompress);


                    using(StreamReader rdr = new StreamReader(data))
                    {
                        //After the 10 hours i've spent testing the last build....
                        //I question the nature of my sanity on why i didn't put this earlier
                        //.... 10 hours
                        var counter = 0;

                        //Current line
                        string? line;

                        //Continously reads each line until it reaches the end
                        while((line = rdr.ReadLine()) != null)
                        {
                            //Single Card
                            Card? card = JsonConvert.DeserializeObject<Card>(line);

                            //You never know
                            if(card == null)
                            {
                                Console.WriteLine("[PROCESSOR][CARD] - Null card... Buh?");
                                continue;
                            }

                            //Checks if the card exists in the database
                            //If not process it and its deck
                            var dbc = await context.GetCard(card.Id);
                            if(dbc == null)
                            {
                                //Always report if a card is not on the database
                                Console.WriteLine($"[PROCESSOR][CARD][{counter}] - Card ('{card.Id}') doesn't exist in the database, Processing...");

                                if(card.SetCode != string.Empty || card.SetCode != null)
                                {
                                    if(set_queue.FindIndex(x => x.SetCode == card.SetCode) == -1)
                                    {
                                        var entry = new SetQueueEntry()
                                        {
                                            SetCode = card.SetCode,
                                            SetSearchURI = card.SetSearchURL
                                        };

                                        set_queue.Add(entry);
                                    }
                                }
                                
                                //Same thing as with Set
                                Console.WriteLine("[PROCESSOR][CARD] - Saving card to the Database!");
                                var card_success = await context.SaveCardData(card);
                                if(card_success)
                                {
                                    Console.WriteLine("[PROCESSOR][CARD] - Success!");
                                    counter++;
                                }
                                else
                                {
                                    Console.WriteLine("[PROCESSOR][CARD] - Failure");
                                    return false;
                                }
                            }
                            else
                            {
                                //Always report this to the user so it gets known no duplicates are being passed through
                                Console.WriteLine($"[PROCESSOR][CARD] - Card ('{card.Id}') already exists in the database, skipping");
                                continue;
                            }

                            //Removing this gets our app rate limited (even bugging the status code, i don't know why)
                            //So we keep this countdown timer to a few secs, reduce as needed
                            //Console.WriteLine($"Complying with scryfall limit policy, a cooldown of {CountdownSecs}s is in place.");
                            //Thread.Sleep(TimeSpan.FromSeconds(CountdownSecs));
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"[PROCESSOR][CARD] - The Scryfall API has return a non-200 code, this function call will return false.\nStatus Code - {(int)code}");
                    return false;
                }
                Console.WriteLine("[PROCESSOR] - Cards have been processed, proceeding to Sets");
                for (int s = 0; s < set_queue.Count; s++)
                {
                    var setcode = set_queue[s].SetCode;

                    Console.WriteLine($"[PROCESSOR][SET] - Set ('{setcode}') doesn't exist in the database, Processing...");

                    var set = await GetSet(setcode);

                    //This is needed so we don't pass a null argument to the DB Check
                    if(set != null)
                    {
                        var dbs = await context.GetSet(set.Name);
                        if(dbs == null)
                        {
                            //This set card list base path aka 'set_search_uri'
                            var card_list_path = set_queue[s].SetSearchURI;

                            //In case of chackpoint we go back here
                            //Down there you will noticed that the card_list_path is changed
                            //To the next page link and passed to BaseClient.GetAsync
                            PAGINATION_CHECKPOINT:
                            var card_list_response = await BaseClient.GetAsync(card_list_path);
                            var card_list_code = card_list_response.StatusCode;

                            if((int)card_list_code == 200)
                            {

                                //Sequential names, messy, but organized
                                var card_list_stream = await card_list_response.Content.ReadAsStreamAsync();
                                var card_list_reader = new StreamReader(card_list_stream);
                                var card_list_data = card_list_reader.ReadToEnd();
                                //I wanted to merge both of those on a one-liner but it would get pretty big
                                //I am already having an hard time reading this much code
                                //Also... I am not writing a function just for this single use
                                var list_dict = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(card_list_data);
                                var card_list = JsonConvert.DeserializeObject<List<Card>>(list_dict["data"].ToString());

                                //Iterate through the generated list
                                for(int c = 0; c < card_list.Count; c++)
                                {
                                    //You never know, i am always checking this, no matter what
                                    var cd = card_list[c];
                                    if(cd != null)
                                    {
                                        //Pass only the IDs to the list
                                        //Read Set.cs for explanation
                                        set.CardIDs.Add(card_list[c].Id);
                                    }
                                }

                                //Pagination as mentioned early in the comments
                                //Here we reset the card_list_path to the next page link
                                //And yes, i will use a goto
                                //gotos my beloved ones
                                if(list_dict["has_more"] == true)
                                {
                                    card_list_path = new Uri(list_dict["next_page"]);
                                    goto PAGINATION_CHECKPOINT;
                                }

                                //Always checks for success so you can report to the user
                                //In case a problem where to occur
                                Console.WriteLine("[PROCESSOR][SET] - Saving set to the Database!");
                                var set_success = await context.SaveSetData(set);
                                if(set_success)
                                {
                                    Console.WriteLine("[PROCESSOR][SET] - Success!");
                                }
                                else
                                {
                                    Console.WriteLine("[PROCESSOR][SET] - Failure");
                                    return false;
                                }
                            }
                            else
                            {
                                //Always report this when dealing with APIs, don't depend on your debugger
                                //Also don't forget which module and wich section is logging
                                Console.WriteLine($"[PROCESSOR][SET] - The Scryfall API has return a non-200 code, this function call will return false.\nStatus Code - {(int)card_list_code}");
                                return false;
                            }
                        }
                         else
                        {
                            //Always report this to the user so it gets known no duplicates are being passed through
                            Console.WriteLine($"[PROCESSOR][SET] - Set ('{set.Code}') already exists in the database, skipping...");
                        }
                    }
                    else
                    {
                        Console.WriteLine("The GetSet Function reported null");
                    }
                    
                    //Removing this gets our app rate limited (even bugging the status code, i don't know why)
                    //So we keep this countdown timer to a few secs, reduce as needed
                    Console.WriteLine($"[PROCESSOR] - Complying with scryfall limit policy, a cooldown of {CountdownSecs}s is in place.");
                    Thread.Sleep(TimeSpan.FromSeconds(CountdownSecs));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PROCESSOR] - An error has occurred\nError:\n{ex}");
                return false;
            }
            return true; 
        }
        
        public void test()
        {
            /*
            Console.WriteLine("Tracking Set Data");
                                //Checks if the set exists in the database
                                //If not processes it.
                                var dbs = await context.GetSet(card.SetName);
                                if(dbs == null)
                                {
                                    //Always report if a set is not on the database
                                    Console.WriteLine($"Set('{card.SetCode}') doesn't exist in the database, Processing...");
                                    if(card.SetName != "" || card.SetName != null)
                                    {
                                        Console.WriteLine($"Set Data:\nSet Code - {card.SetCode}\nSet ID - {card.SetId}\nSet Name - {card.SetName}");
                                        
                                        //Fetches set data normally from the API about this set
                                        //We will only fill the CardIDs field.
                                        var set_data = await GetSet(card.SetCode);

                                        //The set card list base path aka 'set_search_uri'
                                        var card_list_path = card.SetSearchURL;

                                        //In case of chackpoint we go back here
                                        //Down there you will noticed that the card_list_path is changed
                                        //To the next page link and passed to BaseClient.GetAsync
                                        PAGINATION_CHECKPOINT:
                                        var card_list_response = await BaseClient.GetAsync(card_list_path);
                                        var card_list_code = card_list_response.StatusCode;

                                        //Always check the response http code
                                        //We could convert the server response
                                        //Into a dynamic dictionary (as seem below, since we don't have a type for listings)
                                        //But i'd rather not do that,i don't like it.
                                        //*hisses*
                                        if((int)card_list_code == 200)
                                        {

                                            //Sequential names, messy, but organized
                                            var card_list_stream = await card_list_response.Content.ReadAsStreamAsync();
                                            var card_list_reader = new StreamReader(card_list_stream);
                                            var card_list_data = card_list_reader.ReadToEnd();
                                            //I wanted to merge both of those on a one-liner but it would get pretty big
                                            //I am already having an hard time reading this much code
                                            //Also... I am not writing a function just for this single use
                                            var list_dict = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(card_list_data);
                                            var card_list = JsonConvert.DeserializeObject<List<Card>>(list_dict["data"].ToString());

                                            //Iterate through the generated list
                                            for(int c = 0; c < card_list.Count; c++)
                                            {
                                                //You never know, i am always checking this, no matter what
                                                var cd = card_list[c];
                                                if(cd != null)
                                                {
                                                    //Pass only the IDs to the list
                                                    //Read Set.cs for explanation
                                                    set_data.CardIDs.Add(card_list[c].Id);
                                                }
                                            }

                                            //Pagination as mentioned early in the comments
                                            //Here we reset the card_list_path to the next page link
                                            //And yes, i will use a goto
                                            //gotos my beloved ones
                                            if(list_dict["has_more"] == true)
                                            {
                                                card_list_path = new Uri(list_dict["next_page"]);
                                                goto PAGINATION_CHECKPOINT;
                                            }

                                            //Always checks for success so you can report to the user
                                            //In case a problem where to occur
                                            Console.WriteLine("Saving set to the Database!");
                                            var set_success = await context.SaveSetData(set_data);
                                            if(set_success)
                                            {
                                                Console.WriteLine("Success!");
                                            }
                                            else
                                            {
                                                Console.WriteLine("Failure");
                                                Console.ReadLine();
                                                Environment.Exit(1);
                                            }

                                        }
                                        else
                                        {
                                            //Always report this when dealing with APIs, don't depend on your debugger
                                            //Also don't forget which module and wich section is logging
                                            Console.WriteLine($"[PROCESSOR][SET] - The Scryfall API has return a non-200 code, this function call will return null.\nStatus Code - {(int)code}");
                                            return false;
                                        } 
                                    }
                                }
                                else
                                {
                                    //Always report this to the user so it gets known no duplicates are being passed through
                                    Console.WriteLine($"Set('{card.SetCode}') already exists in the database, skipping...");
                                }
                                */
        }

    }
}
