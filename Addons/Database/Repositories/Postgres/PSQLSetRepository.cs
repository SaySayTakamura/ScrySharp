
using Marten;
using ScrySharp.Addons.TypeDefs;

namespace ScrySharp.Addons.Database.Repositories
{
    public class PSQLSetRepository : ISetRepository
    {
        private readonly IDocumentStore _store;

        //Connection string follows this format:
        //Format: var store = DocumentStore.For("host=localhost;database=marten_testing;password=mypassword;username=someuser");
        //Taken from: https://github.com/JasperFx/marten/blob/master/docs/getting-started.md
        public PSQLSetRepository(string connectionString)
        {
            _store = DocumentStore.For(opts =>
            {
                opts.Connection(connectionString);
            });
        }

        public async Task<Set?> Get(Guid id)
        {
            try
            {   
                await using var session = _store.LightweightSession();
                var entry = await session.Query<DBSet>().FirstOrDefaultAsync(x => x.set.Id == id);
                if(entry != null)
                {
                    return entry.set;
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
                await using var session = _store.LightweightSession();
                var entry = await session.Query<DBSet>().FirstOrDefaultAsync(x => x.set.Name == name);
                if(entry != null)
                {
                    return entry.set;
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
                await using var session = _store.LightweightSession();
                DBSet entry = new DBSet
                {
                    set = iset
                };
                session.Store(entry);
                await session.SaveChangesAsync();
                return true;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"[ERROR] - {ex}");
            }
            return false;
        }

        public async Task<bool> UpdateSet(Guid id, Set newset)
        {
            try
            {
                await using var session = _store.LightweightSession();
                var entry = await session.Query<DBSet>().FirstOrDefaultAsync(x => x.set.Id == id);
                if(entry != null)
                {
                    var UpdatedEntry = entry;
                    UpdatedEntry.set = newset;
                    session.Update(UpdatedEntry);
                    await session.SaveChangesAsync();
                    return true;
                }
                else
                {
                    Console.WriteLine("Entry does not exist in the database");
                    return false;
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
                await using var session = _store.LightweightSession();
                var entry = await session.Query<DBSet>().FirstOrDefaultAsync(x => x.set.Name == name);
                if(entry != null)
                {
                    var UpdatedEntry = entry;
                    UpdatedEntry.set = newset;
                    session.Update(UpdatedEntry);
                    await session.SaveChangesAsync();
                    return true;
                }
                else
                {
                    Console.WriteLine("Entry does not exist in the database");
                    return false;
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
                await using var session = _store.LightweightSession();
                var entry = await session.Query<DBSet>().FirstOrDefaultAsync(x => x.set.Id == id);
                if(entry != null)
                {
                    session.Delete(entry);
                    await session.SaveChangesAsync();
                    return true;
                }
                else
                {
                    Console.WriteLine("Entry does not exist in the database");
                    return false;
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
                await using var session = _store.LightweightSession();
                var entry = await session.Query<DBSet>().FirstOrDefaultAsync(x => x.set.Name == name);
                if(entry != null)
                {
                    session.Delete(entry);
                    await session.SaveChangesAsync();
                    return true;
                }
                else
                {
                    Console.WriteLine("Entry does not exist in the database");
                    return false;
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