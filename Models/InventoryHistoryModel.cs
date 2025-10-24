using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneShop.Models
{
    [Table("inventoryhistory")]
    public class InventoryHistoryModel : BaseModel
    {
        [PrimaryKey("history_id")]
        public int history_id { get; set; }

        [Column("quantity_change")]
        public int quantity_change { get; set; }

        [Column("previous_quantity")]
        public int previous_quantity { get; set; }

        [Column("new_quantity")]
        public int new_quantity { get; set; }

        [Column("change_date")]
        public DateTime change_date { get; set; }

        [Column("change_type")]
        public string change_type { get; set; }

        [Column("related_id")]
        public int related_id { get; set; }

        [Column("user_id")]
        public int user_id { get; set; }

        [Column("notes")]
        public string notes { get; set; }
        [Column("phone_id")]
        public int phone_id { get; set; }
    }
}
