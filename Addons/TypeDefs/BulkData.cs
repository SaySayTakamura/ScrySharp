using NetTopologySuite.IO;
using Newtonsoft.Json;

//API Reference
//Link: https://scryfall.com/docs/api/bulk-data
namespace ScrySharp.Addons.TypeDefs
{
    public class BulkData
    {
        [JsonProperty("id")]
        public Guid Id { get; set; } = Guid.Empty;

        [JsonProperty("uri")]
        public Uri URL { get; set; } = new Uri("about:blank");

        [JsonProperty("type")]
        public string Type { get; set; } = string.Empty;

        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;

        [JsonProperty("description")]
        public string Description { get; set; } = string.Empty;

        [JsonProperty("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [JsonProperty("jsonl_download_uri")]
        public Uri JSONLDownloadURL { get; set; } = new Uri("about:blank");

        [JsonProperty("compressed_size")]
        public int CompressedSize { get; set; } = -1;

        public BulkData()
        {
            
        }


    }
}