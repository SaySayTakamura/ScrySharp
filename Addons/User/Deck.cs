namespace ScrySharp.Addons.User
{
    public class Deck
    {
        public string Name { get; set; } = string.Empty;
        public List<Guid> CardIDs { get; set; } = new List<Guid>();

        public Deck()
        {
            
        }
    }
}