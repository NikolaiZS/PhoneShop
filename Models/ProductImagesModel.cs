using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneShop.Models
{
    [Table("product_images")]
    public class ProductImagesModel : BaseModel
    {
        [PrimaryKey("image_id")]
        public int image_id { get; set; }

        [Column("phone_id")]
        public int phone_id { get; set; }

        [Column("image_data")]
        public string image_path { get; set; }

        [Column("is_primary")]
        public bool is_primary { get; set; }

        [Column("alt_text")]
        public string alt_text { get; set; }
    }
}
