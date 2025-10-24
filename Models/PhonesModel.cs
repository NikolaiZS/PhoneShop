using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace PhoneShop.Models
{
    [Table("phones")]

    public class PhonesModel: BaseModel
    {
        [PrimaryKey("phone_id")]
        public int phone_id {  get; set; }
        [Column("brand_id")]
        public int brand_id { get; set; }
        [Column("model_name")]
        public string model_name {  get; set; }
        [Column("release_year")]
        public int release_year { get; set; }
        [Column("operating_system")]
        public string operating_system {  get; set; }
        [Column("screen_size")]
        public decimal screen_size { get; set; }
        [Column("resolution")]
        public string resolution { get; set; }
        [Column("ram_gb")]
        public int ram_gb { get; set; }
        [Column("storage_gb")]
        public int storage_gb { get; set; }
        [Column("battery_mah")]
        public int battery_mah { get; set; }
        [Column("processor")]
        public string processor {  get; set; }
        [Column("camera_main_mp")]
        public decimal camera_main_mp {  get; set; }
        [Column("description")]
        public string description { get; set; }
        [Column("created_at")]
        public DateTime created_at { get; set; }
        [Column("updated_at")]
        public DateTime updated_at { get; set; }
        [Column("price")]
        public decimal price {  get; set; }
    }
}
