using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneShop.Models
{
    [Table("supplies")]
    public class SuppliesModel : BaseModel
    {
        [PrimaryKey("supply_id")]
        public int supply_id { get; set; }

        [Column("supplier_id")]
        public int supplier_id { get; set; }

        [Column("manager_id")]
        public int? manager_id { get; set; }

        [Column("supply_date")]
        public DateTime supply_date { get; set; }

        [Column("expected_delivery_date")]
        public DateTime expected_delivery_date { get; set; }

        [Column("actual_delivery_date")]
        public DateTime actual_delivery_date { get; set; }

        [Column("status")]
        public string status { get; set; }

        [Column("total_cost")]
        public decimal total_cost { get; set; }

        [Column("payment_status")]
        public string payment_status { get; set; }

        [Column("warehouse_location")]
        public string warehouse_location { get; set; }

        [Column("notes")]
        public string notes { get; set; }
    }
}
