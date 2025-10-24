using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace PhoneShop.Models
{
    [Table("users")]
    public class UsersModel : BaseModel
    {
        [PrimaryKey("user_id")]
        public int user_id { get; set; }

        [Column("username")]
        public string username { get; set; }

        [Column("password_hash")]
        public string password_hash { get; set; }

        [Column("email")]
        public string email { get; set; }

        [Column("full_name")]
        public string full_name { get; set; }

        [Column("phone_number")]
        public string phone_number { get; set; }

        [Column("address")]
        public string address { get; set; }

        [Column("created_at")]
        public DateTime created_at { get; set; }

        [Column("is_active")]
        public bool is_active { get; set; }

        [Column("role")]
        public string role { get; set; }
    }
}
