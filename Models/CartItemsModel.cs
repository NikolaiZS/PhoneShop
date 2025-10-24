using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace PhoneShop.Models
{
    [Table("cartitems")]
    public class CartItemsModel : BaseModel
    {
        [PrimaryKey("cart_item_id")]
        public int cart_item_id { get; set; }

        [Column("cart_id")]
        public int cart_id { get; set; }

        [Column("quantity")]
        public int quantity { get; set; }

        [Column("added_at")]
        public DateTime added_at { get; set; }
        [Column("phone_id")]
        public int phone_id { get; set; }
    }
}
