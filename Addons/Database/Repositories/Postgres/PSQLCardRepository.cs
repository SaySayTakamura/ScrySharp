
using Marten;
using ScrySharp.Addons.TypeDefs;

namespace ScrySharp.Addons.Database.Repositories
{
    public class PSQLCardRepository : ICardRepository
    {
        private readonly IDocumentStore _store;

        //Connection string follows this format:
        //Format: var store = DocumentStore.For("host=localhost;database=marten_testing;password=mypassword;username=someuser");
        //Taken from: https://github.com/JasperFx/marten/blob/master/docs/getting-started.md
        public PSQLCardRepository(string connectionString)
        {
            _store = DocumentStore.For(opts =>
            {
                opts.Connection(connectionString);
            });
        }

        public async Task<Card?> Get(Guid id)
        {
            try
            {   
                await using var session = _store.LightweightSession();
                var entry = await session.Query<DBCard>().FirstOrDefaultAsync(x => x.card.Id == id);
                if(entry != null)
                {
                    return entry.card;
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
                await using var session = _store.LightweightSession();
                var entry = await session.Query<DBCard>().FirstOrDefaultAsync(x => x.card.Name == name);
                if(entry != null)
                {
                    return entry.card;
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
                await using var session = _store.LightweightSession();
                DBCard entry = new DBCard
                {
                    card = icard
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

        public async Task<bool> UpdateCard(Guid id, Card newcard)
        {
            try
            {
                await using var session = _store.LightweightSession();
                var entry = await session.Query<DBCard>().FirstOrDefaultAsync(x => x.card.Id == id);
                if(entry != null)
                {
                    var UpdatedEntry = entry;
                    UpdatedEntry.card = newcard;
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

        public async Task<bool> UpdateCard(string name, Card newcard)
        {
            try
            {
                await using var session = _store.LightweightSession();
                var entry = await session.Query<DBCard>().FirstOrDefaultAsync(x => x.card.Name == name);
                if(entry != null)
                {
                    var UpdatedEntry = entry;
                    UpdatedEntry.card = newcard;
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
        public async Task<bool> DeleteCard(Guid id)
        {
            try
            {
                await using var session = _store.LightweightSession();
                var entry = await session.Query<DBCard>().FirstOrDefaultAsync(x => x.card.Id == id);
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

        public async Task<bool> DeleteCard(string name)
        {
            try
            {
                await using var session = _store.LightweightSession();
                var entry = await session.Query<DBCard>().FirstOrDefaultAsync(x => x.card.Name == name);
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