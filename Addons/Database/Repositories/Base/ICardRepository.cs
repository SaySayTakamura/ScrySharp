using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ScrySharp.Addons.TypeDefs;

namespace ScrySharp.Addons.Database.Repositories
{
    public interface ICardRepository
    {
        //Crud Methods
        
        Task<Card?> Get(Guid id);
        Task<Card?> Get(string name);
        Task<bool> SaveToStorage(Card icard);
        Task<bool> UpdateCard(Guid id, Card newcard);
        Task<bool> UpdateCard(string name, Card newcard);
        Task<bool> DeleteCard(Guid id);
        Task<bool> DeleteCard(string name);
    }
}
