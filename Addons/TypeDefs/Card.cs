using JasperFx;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;



//API Reference
//Link: https://scryfall.com/docs/api/cards
namespace ScrySharp.Addons.TypeDefs
{

    public class RelatedCard
    {
        [JsonProperty("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [JsonProperty("object")]
        public string Object { get; set; } = string.Empty;

        [JsonProperty("component")]
        public string Component { get; set; } = string.Empty;

        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;

        [JsonProperty("type_line")]
        public string TypeLine { get; set; } = string.Empty;

        [JsonProperty("uri")]
        public Uri URL { get; set; } = new Uri("about:blank");

        public RelatedCard()
        {

        }
    }

    public class CardFace
    {
        //Nullables
        [JsonProperty("artist")]
        public string? ArtistName { get; set; } = null;

        [JsonProperty("artist_id")]
        public Guid? ArtistID { get; set; } = null;

        [JsonProperty("cmc")]
        public decimal? CMC { get; set; } = null;

        [JsonProperty("color_indicator")]
        public List<string>? ColorIndicator { get; set; } = null;

        [JsonProperty("colors")]
        public List<string>? Colors { get; set; } = null;

        [JsonProperty("defense")]
        public string? Defense { get; set; } = null;

        [JsonProperty("flavor_text")]
        public string? FlavorText { get; set; } = null;

        [JsonProperty("illustration_id")]
        public Guid? IllustrationId { get; set; } = null;

        [JsonProperty("image_uris")]
        public Dictionary<string, string>? ImageUrls { get; set; } = null;

        [JsonProperty("layout")]
        public string? Layout { get; set; } = null;

        [JsonProperty("loyalty")]
        public string? Loyalty { get; set; } = null;

        [JsonProperty("oracle_id")]
        public Guid? OracleId { get; set; } = null;

        [JsonProperty("oracle_text")]
        public string? OracleText { get; set; } = null;

        [JsonProperty("power")]
        public string? Power { get; set; } = null;

        [JsonProperty("printed_name")]
        public string? PrintedName { get; set; } = null;

        [JsonProperty("printed_text")]
        public string? PrintedText { get; set; } = null;

        [JsonProperty("printed_type_line")]
        public string? PrintedTypeLine { get; set; } = null;

        [JsonProperty("toughness")]
        public string? Toughness { get; set; } = null;

        [JsonProperty("type_line")]
        public string? TypeLine { get; set; } = null;

        [JsonProperty("watermark")]
        public string? Watermark { get; set; } = null;

        //Non-Nullables
        [JsonProperty("mana_cost")]
        public string ManaCost { get; set; } = string.Empty;

        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;

        [JsonProperty("object")]
        public string Object { get; set; } = string.Empty;


        public CardFace()
        {

        }

    }

    public class Preview
    {
        [JsonProperty("previewed_at")]
        public DateOnly? PreviewdAt { get; set; } = null;
        [JsonProperty("source_uri")]
        public Uri? SourceURL { get; set; } = null;
        [JsonProperty("source")]
        public string? Source { get; set; } = null;

        public Preview()
        {

        }
    }

    public class Card
    {
        //Nullables
        [JsonProperty("arena_id")]
        public int? ArenaID { get; set; } = null;

        [JsonProperty("mtgo_id")]
        public int? MTGOID { get; set; } = null;

        [JsonProperty("mtgo_foil_id")]
        public int? MTGOFoilID { get; set; } = null;

        [JsonProperty("multiverse_ids")]
        public List<int>? MultiverseIds { get; set; } = null;

        [JsonProperty("resource_id")]
        public string? ResourceID { get; set; } = null;

        [JsonProperty("tcgplayer_id")]
        public int? TCGPlayerID { get; set; } = null;

        [JsonProperty("tcgplayer_etched_id")]
        public int? TCGPlayerEtchedID { get; set; } = null;

        [JsonProperty("oracle_id")]
        public Guid? OracleId { get; set; } = null;

        [JsonProperty("cardmarket_id")]
        public int? CardMarketId { get; set; } = null;

        [JsonProperty("all_parts")]
        public List<RelatedCard>? AllParts { get; set; } = null;

        [JsonProperty("card_faces")]
        public List<CardFace>? CardFaces { get; set; } = null;

        [JsonProperty("color_indicator")]
        public List<string>? ColorIndicator { get; set; } = null;

        [JsonProperty("colors")]
        public List<string>? Colors { get; set; } = null;

        [JsonProperty("defense")]
        public string? Defense { get; set;} = null;

        [JsonProperty("edhrec_rank")]
        public int? EDHRECRank { get; set; } = null;

        [JsonProperty("game_changer")]
        public bool? GameChanger { get; set; } = null;

        [JsonProperty("hand_modifier")]
        public string? HandModifier { get; set; } = null;

        [JsonProperty("life_modifier")]
        public string? LifeModifier { get; set; } = null;

        [JsonProperty("loyalty")]
        public string? Loyalty { get; set; } = null;

        [JsonProperty("mana_cost")]
        public string? ManaCost { get; set; } = null;

        [JsonProperty("oracle_text")]
        public string? OracleText { get; set; } = null;

        [JsonProperty("penny_rank")]
        public int? PennyRank { get; set; } = null;

        [JsonProperty("power")]
        public string? Power { get; set; } = null;

        [JsonProperty("produced_mana")]
        public List<string>? ProducedMana { get; set; } = null;

        [JsonProperty("toughness")]
        public string? Toughness { get; set; } = null;

        [JsonProperty("artist")]
        public string? ArtistName { get; set; } = null;

        [JsonProperty("artist_ids")]
        public List<Guid>? ArtistIDs { get; set; } = null;

        [JsonProperty("attraction_lights")]
        public List<int>? AttractionLights { get; set; } = null;

        [JsonProperty("content_warning")]
        public bool? ContentWarning { get; set; } = null;

        [JsonProperty("flavor_name")]
        public string? FlavorName { get; set; } = null;

        [JsonProperty("flavor_text")]
        public string? FlavorText { get; set; } = null;

        [JsonProperty("frame_effects")]
        public List<string>? FrameEffects { get; set; } = null;

        [JsonProperty("illustration_id")]
        public Guid? IllustrationID { get; set; } = null;

        [JsonProperty("image_uris")]
        public Dictionary<string, string>? ImageUrls { get; set; } = null;

        [JsonProperty("printed_name")]
        public string? PrintedName { get; set; } = null;

        [JsonProperty("printed_text")]
        public string? PrintedText { get; set; } = null;

        [JsonProperty("printed_type_line")]
        public string? PrintedTypeLine { get; set; } = null;

        [JsonProperty("promo_types")]
        public List<string>? PromoTypes { get; set; } = null;

        [JsonProperty("purchase_uris")]
        public Dictionary<string, string>? PurchaseURLs { get; set; } = null;

        [JsonProperty("variation_of")]
        public Guid? VariationOf { get; set; } = null;

        [JsonProperty("security_stamp")]
        public string? SecurityStamp { get; set; } = null;

        [JsonProperty("watermark")]
        public string? Watermark { get; set; } = null;

        [JsonProperty("preview")]
        public Preview? Preview { get; set; } = null;



        //Non-Nullables
        [JsonProperty("object")]
        public string Object { get; set; } = string.Empty;

        [JsonProperty("id")]
        public Guid Id { get; set; } = Guid.Empty;

        
        
        
        
        
        
        
        
        


        





        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;

        [JsonProperty("lang")]
        public string Language { get; set; } = string.Empty;

        [JsonProperty("released_at")]
        public DateOnly ReleasedAt { get; set; }

        [JsonProperty("uri")]
        public Uri APIUrl { get; set; } = new Uri("about:blank");

        [JsonProperty("scryfall_uri")]
        public Uri ScryfallUrl { get; set; } = new Uri("about:blank");

        [JsonProperty("layout")]
        public string Layout { get; set; } = string.Empty;

        [JsonProperty("highres_image")]
        public bool HighResImage { get; set; } = false;

        [JsonProperty("image_status")]
        public string ImageStatus { get; set; } = string.Empty;

        [JsonProperty("image_updated_at")]
        public DateTime ImageUpdatedAt { get; set; } = DateTime.Now;

        

       

        [JsonProperty("cmc")]
        public decimal CMC { get; set; } = decimal.Zero;

        [JsonProperty("type_line")]
        public string TypeLine { get; set; } = string.Empty;

        


        [JsonProperty("color_identity")]
        public List<string> ColorIdentity { get; set; } = new List<string>();

        [JsonProperty("keywords")]
        public List<string> Keywords { get; set; } = new List<string>();

        [JsonProperty("legalities")]
        public Dictionary<string, string> Legalities { get; set; } = new Dictionary<string, string>();

        [JsonProperty("games")]
        public List<string> Games { get; set; } = new List<string>();

        [JsonProperty("reserved")]
        public bool Reserved { get; set; } = false;



        [JsonProperty("foil")]
        public bool Foil { get; set; } = false;

        [JsonProperty("nonfoil")]
        public bool NonFoil { get; set; } = false;

        [JsonProperty("finishes")]
        public List<string> Finishes { get; set; } = new List<string>();

        [JsonProperty("oversized")]
        public bool Oversized { get; set; } = false;

        [JsonProperty("promo")]
        public bool Promo { get; set; } = false;

        [JsonProperty("reprint")]
        public bool Reprint { get; set; } = false;

        [JsonProperty("variation")]
        public bool Variation { get; set; } = false;

        [JsonProperty("set_id")]
        public Guid SetId { get; set; } = Guid.Empty;

        [JsonProperty("set")]
        public string SetCode { get; set; } = string.Empty;

        [JsonProperty("set_name")]
        public string SetName { get; set; } = string.Empty;

        [JsonProperty("set_type")]
        public string SetType { get; set; } = string.Empty;

        [JsonProperty("set_uri")]
        public Uri SetURL { get; set; } = new Uri("about:blank");

        [JsonProperty("set_search_uri")]
        public Uri SetSearchURL { get; set; } = new Uri("about:blank");

        [JsonProperty("scryfall_set_uri")]
        public Uri ScryfallSetURL { get; set; } = new Uri("about:blank");

        [JsonProperty("rulings_uri")]
        public Uri RulingsURL { get; set; } = new Uri("about:blank");

        [JsonProperty("prints_search_uri")]
        public Uri PrintsSearchURL { get; set; } = new Uri("about:blank");

        [JsonProperty("collector_number")]
        public string CollectorNumber { get; set; } = string.Empty;

        [JsonProperty("digital")]
        public bool Digital { get; set; } = false;

        [JsonProperty("rarity")]
        public string Rarity { get; set; } = string.Empty;

        [JsonProperty("card_back_id")]
        public Guid CardBackID { get; set; } = Guid.Empty;

        [JsonProperty("border_color")]
        public string BorderColor { get; set; } = string.Empty;

        [JsonProperty("frame")]
        public string Frame { get; set; } = string.Empty;

        [JsonProperty("full_art")]
        public bool FullArt { get; set; } = false;

        [JsonProperty("textless")]
        public bool Textless { get; set; } = false;

        [JsonProperty("booster")]
        public bool Booster { get; set; } = false;

        [JsonProperty("story_spotlight")]
        public bool StorySpotlight { get; set; } = false;



        [JsonProperty("prices")]
        public Dictionary<string, string> Prices { get; set; } = new Dictionary<string, string>();

        [JsonProperty("related_uris")]
        public Dictionary<string, string> RelatedURLs { get; set; } = new Dictionary<string, string>();

        

        public Card()
        {

        }
    }

    public class DBCard
    {
        
        //Postgres Marten ID
        //Auto generated by Marten
        [Identity]
        public Guid id { get; set; } = Guid.Empty;

        //MongoDB ID
        //Remains null if Postgres
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string? mongoid { get; set; }

        //Card Object
        public Card? card { get; set; } = null;       
    }
}
