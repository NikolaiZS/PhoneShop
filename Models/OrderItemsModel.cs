using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneShop.Models
{
    [Table("orderitems")]
    public class OrderItemsModel : BaseModel
    {
        [PrimaryKey("order_item_id")]
        public int order_item_id { get; set; }

        [Column("order_id")]
        public int order_id { get; set; }

        [Column("quantity")]
        public int quantity { get; set; }

        [Column("unit_price")]
        public decimal unit_price { get; set; }

        [Column("discount_amount")]
        public decimal discount_amount { get; set; }
        [Column("phone_id")]
        public int phone_id { get; set; }
    }
}
