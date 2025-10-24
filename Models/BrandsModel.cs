using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace PhoneShop.Models
{
    [Table("brands")]
    public class BrandsModel : BaseModel
    {
        [PrimaryKey("brand_id")]
        public int brand_id { get; set; }

        [Column("brand_name")]
        public string brand_name { get; set; }

        [Column("description")]
        public string description { get; set; }

        [Column("country_of_origin")]
        public string country_of_origin { get; set; }

        [Column("website")]
        public string website { get; set; }

        [Column("logo_url")]
        public string logo_url { get; set; }
    }
}
