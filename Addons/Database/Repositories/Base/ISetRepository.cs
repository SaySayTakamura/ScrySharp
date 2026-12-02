using ScrySharp.Addons.TypeDefs;

namespace ScrySharp.Addons.Database.Repositories
{
    public interface ISetRepository
    {
        Task<Set?> Get(Guid id);
        Task<Set?> Get(string name);
        Task<bool> SaveToStorage(Set iset);
        Task<bool> UpdateSet(Guid id, Set newset);
        Task<bool> UpdateSet(string name, Set newset);
        Task<bool> DeleteSet(Guid id);
        Task<bool> DeleteSet(string name);
    }
}