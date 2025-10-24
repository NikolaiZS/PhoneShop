using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneShop.Models
{
    [Table("supplyitems")]
    public class SupplyItemsModel : BaseModel
    {
        [PrimaryKey("supply_item_id")]
        public int supply_item_id { get; set; }

        [Column("supply_id")]
        public int supply_id { get; set; }
        [Column("phone_id")]
        public int phone_id { get; set; }

        [Column("quantity")]
        public int quantity { get; set; }

        [Column("unit_cost")]
        public decimal unit_cost { get; set; }

        [Column("total_cost")]
        public decimal total_cost { get; set; }

        [Column("received_quantity")]
        public int received_quantity { get; set; }

        [Column("quality_check")]
        public string quality_check { get; set; }

        [Column("notes")]
        public string notes { get; set; }
    }
}
