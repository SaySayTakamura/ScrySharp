using MongoDB.Driver;

using ScrySharp.Addons.TypeDefs;

namespace ScrySharp.Addons.Database.Repositories
{
    public class MongoSetRepository : ISetRepository
    {
        private readonly IMongoCollection<DBSet> _collection;

        public MongoSetRepository(MongoClient dbClient)
        {
            var database = dbClient.GetDatabase("Index");
            var colNames = database.ListCollectionNames().ToList();
            if(colNames.Contains("Sets"))
            {
                _collection = database.GetCollection<DBSet>("Sets");
            }
            else
            {
                Console.WriteLine("Sets Collection does not exists, creating collection");
                database.CreateCollection("Sets");
                Console.WriteLine("Done! Assigning Collection!");
                _collection = database.GetCollection<DBSet>("Sets");
                Console.WriteLine("Done!");
            }
        }

        public async Task<Set?> Get(Guid id)
        {
            try
            {
                var Entry = await _collection.Find(x=> x.set.Id == id).FirstOrDefaultAsync();
                if(Entry != null)
                {
                    return Entry.set;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] - {ex}");
            }
            
            return null;
        }
        public async Task<Set?> Get(string name)
        {
            try
            {
                var Entry = await _collection.Find(x=> x.set.Name == name).FirstOrDefaultAsync();
                if(Entry != null)
                {
                    return Entry.set;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] - {ex}");
            }
            
            return null;
        }

        public async Task<bool> SaveToStorage(Set iset)
        {
            try
            {
                DBSet entry = new DBSet
                {
                    set = iset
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

        public async Task<bool> UpdateSet(Guid id, Set newset)
        {
            try
            {
                var entry = await Get(id);
                if(entry != null)
                {

                    DBSet nentry = new DBSet
                    {
                        set = newset
                    };
                    await _collection.ReplaceOneAsync(x=> x.set.Id == id, nentry);
                    return true;
                }
            }
            catch (Exception ex)
            {
                
                Console.WriteLine($"[ERROR] - {ex}");
            }
            return false;
        }

        public async Task<bool> UpdateSet(string name, Set newset)
        {
            try
            {
                var entry = await Get(name);
                if(entry != null)
                {
                    DBSet nentry = new DBSet
                    {
                        set = newset
                    };
                    await _collection.ReplaceOneAsync(x=> x.set.Name == name, nentry);
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] - {ex}");
            }
            return false;
        }

        public async Task<bool> DeleteSet(Guid id)
        {
            try
            {
                var entry = await Get(id);
                if(entry != null)
                {
                    await _collection.DeleteOneAsync(x=> x.set.Id == id);
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] - {ex}");
            }
            return false;
        }

        public async Task<bool> DeleteSet(string name)
        {
            try
            {    
                var entry = await Get(name);
                if(entry != null)
                {

                    await _collection.DeleteOneAsync(x=> x.set.Name == name);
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