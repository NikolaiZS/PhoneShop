using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace PhoneShop.Models
{
    [Table("suppliers")]
    public class SuppliersModel : BaseModel
    {
        [PrimaryKey("supplier_id")]
        public int supplier_id { get; set; }

        [Column("company_name")]
        public string company_name { get; set; }

        [Column("contact_person")]
        public string contact_person { get; set; }

        [Column("email")]
        public string email { get; set; }

        [Column("phone_number")]
        public string phone_number { get; set; }

        [Column("address")]
        public string address { get; set; }

        [Column("tax_id")]
        public string tax_id { get; set; }

        [Column("contract_details")]
        public string contract_details { get; set; }

        [Column("reliability_rating")]
        public decimal reliability_rating { get; set; }

        [Column("is_active")]
        public bool is_active { get; set; }

        [Column("created_at")]
        public DateTime created_at { get; set; }

        [Column("updated_at")]
        public DateTime updated_at { get; set; }
    }
}
