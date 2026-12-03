namespace ScrySharp.Addons.Config
{
    //Environment Variable Set
    public class EVARSet
    {
        public string? DatabaseDriver { get; set; } = string.Empty;
        public string? DatabaseConnectionString { get; set; } = string.Empty;

        public string? BulkSet { get; set; } = string.Empty;
    }
}