using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneShop.Models
{
    [Table("orders")]
    public class OrdersModel : BaseModel
    {
        [PrimaryKey("order_id")]
        public int order_id { get; set; }

        [Column("user_id")]
        public int user_id { get; set; }

        [Column("order_date")]
        public DateTime order_date { get; set; }

        [Column("total_amount")]
        public decimal total_amount { get; set; }

        [Column("status")]
        public string status { get; set; }

        [Column("shipping_address")]
        public string shipping_address { get; set; }

        [Column("billing_address")]
        public string billing_address { get; set; }

        [Column("payment_method")]
        public string payment_method { get; set; }

        [Column("tracking_number")]
        public string tracking_number { get; set; }

        [Column("notes")]
        public string notes { get; set; }
    }
}
