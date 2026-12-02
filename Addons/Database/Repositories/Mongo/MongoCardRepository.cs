using MongoDB.Driver;
using ScrySharp.Addons.TypeDefs;

namespace ScrySharp.Addons.Database.Repositories
{
    public class MongoCardRepository : ICardRepository
    {
        private readonly IMongoCollection<DBCard> _collection;

        public MongoCardRepository(MongoClient dbClient)
        {
            var database = dbClient.GetDatabase("Index");
            var colNames = database.ListCollectionNames().ToList();
            if(colNames.Contains("Cards"))
            {
                _collection = database.GetCollection<DBCard>("Cards");
            }
            else
            {
                Console.WriteLine("Cards Collection does not exists, creating collection");
                database.CreateCollection("Cards");
                Console.WriteLine("Done! Assigning Collection!");
                _collection = database.GetCollection<DBCard>("Cards");
                Console.WriteLine("Done!");
            }
        }

        public async Task<Card?> Get(Guid id)
        {
            try
            {
                var Entry = await _collection.Find(x=> x.card.Id == id).FirstOrDefaultAsync();
                if(Entry != null)
                {
                    return Entry.card;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] - {ex}");
            }
            
            return null;
        }
        public async Task<Card?> Get(string name)
        {
            try
            {
                var Entry = await _collection.Find(x=> x.card.Name == name).FirstOrDefaultAsync();
                if(Entry != null)
                {
                    return Entry.card;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] - {ex}");
            }
            
            return null;
        }

        public async Task<bool> SaveToStorage(Card icard)
        {
            try
            {
                DBCard entry = new DBCard
                {
                    card = icard
                };
                await _collection.InsertOneAsync(entry);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] - {ex}");
            }
            return false;
        }

        public async Task<bool> UpdateCard(Guid id, Card newcard)
        {
            try
            {
                var entry = await Get(id);
                if(entry != null)
                {

                    DBCard nentry = new DBCard
                    {
                        card = newcard
                    };
                    await _collection.ReplaceOneAsync(x=> x.card.Id == id, nentry);
                    return true;
                }
            }
            catch (Exception ex)
            {
                
                Console.WriteLine($"[ERROR] - {ex}");
            }
            return false;
        }

        public async Task<bool> UpdateCard(string name, Card newcard)
        {
            try
            {
                var entry = await Get(name);
                if(entry != null)
                {

                    DBCard nentry = new DBCard
                    {
                        card = newcard
                    };
                    await _collection.ReplaceOneAsync(x=> x.card.Name == name, nentry);
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] - {ex}");
            }
            return false;
        }

        public async Task<bool> DeleteCard(Guid id)
        {
            try
            {
                var entry = await Get(id);
                if(entry != null)
                {

                    await _collection.DeleteOneAsync(x=> x.card.Id == id);
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] - {ex}");
            }
            return false;
        }

        public async Task<bool> DeleteCard(string name)
        {
            try
            {    
                var entry = await Get(name);
                if(entry != null)
                {

                    await _collection.DeleteOneAsync(x=> x.card.Name == name);
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] - {ex}");
            }
            return false;
        }

    }
}