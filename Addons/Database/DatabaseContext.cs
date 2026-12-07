using MongoDB.Driver;
using ScrySharp.Addons.Database.Repositories;
using ScrySharp.Addons.TypeDefs;

namespace ScrySharp.Addons.Database
{
    public class DatabaseContext
    {
        private readonly ICardRepository cardRepository;
        private readonly ISetRepository setRepository;
        private readonly string dbDriver;

        public DatabaseContext(string driver, string dbPath = "")
        {
            var driv = driver.Trim().ToLower();
            if(driv == "mongo")
            {
                dbDriver = "mongo";
                //Creates a single connection to the database
                //Instead of creating one connection to each repository
                //Creates a single connection that several repositories can use
                //var mongo_client = new MongoClient("mongodb://repoUser:996854@mongodb:4547");
                var mongo_client = new MongoClient(dbPath);
                cardRepository = new MongoCardRepository(mongo_client);
                setRepository = new MongoSetRepository(mongo_client);
            }
            else if(driv == "postgres")
            {
                dbDriver = "postgresql";
                var connectionString = dbPath;
                cardRepository = new PSQLCardRepository($"{connectionString}database=cards");
                setRepository = new PSQLSetRepository($"{connectionString}database=sets");
            }
            else
            {
                Console.WriteLine($"Invalid Driver Selection\nSelected driver: {driv}");
                Environment.Exit(0);
                Console.ReadLine();
            }
        }

        //Cards
        public async Task<Card?> GetCard(Guid id)
        {
            var c = await cardRepository.Get(id);
            if (c != null)
            {
                return c;
            }
            return null;
        }
        public async Task<Card?> GetCard(string name)
        {
            var c = await cardRepository.Get(name);
            if (c != null)
            {
                return c;
            }
            return null;
        }
        public async Task<bool> SaveCardData(Card card)
        {
            var s = await cardRepository.SaveToStorage(card);
            return s;
        }
        public async Task<bool> UpdateCard(Guid id, Card ncard)
        {
            var s = await cardRepository.UpdateCard(id, ncard);

            return s;
        }
        public async Task<bool> UpdateCard(string name, Card ncard)
        {
            var s = await cardRepository.UpdateCard(name, ncard);

            return s;
        }
        public async Task<bool> DeleteCard(Guid id)
        {
            var s = await cardRepository.DeleteCard(id);

            return s;
        }
        public async Task<bool> DeleteCard(string name)
        {
            var s = await cardRepository.DeleteCard(name);

            return s;
        }
       
        //Sets
        public async Task<Set?> GetSet(Guid id)
        {
            var s = await setRepository.Get(id);
            if (s != null)
            {
                return s;
            }
            return null;
        }
        public async Task<Set?> GetSet(string name)
        {
            var s = await setRepository.Get(name);
            if (s != null)
            {
                return s;
            }
            return null;
        }
        public async Task<bool> SaveSetData(Set set)
        {
            var s = await setRepository.SaveToStorage(set);
            return s;
        }
        public async Task<bool> UpdateSet(Guid id, Set nset)
        {
            var s = await setRepository.UpdateSet(id, nset);

            return s;
        }
        public async Task<bool> UpdateSet(string name, Set nset)
        {
            var s = await setRepository.UpdateSet(name, nset);

            return s;
        }
        public async Task<bool> DeleteSet(Guid id)
        {
            var s = await setRepository.DeleteSet(id);

            return s;
        }
        public async Task<bool> DeleteSet(string name)
        {
            var s = await setRepository.DeleteSet(name);

            return s;
        }
    }
}
