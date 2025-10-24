using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace PhoneShop.Models
{
    [Table("director_tasks")]
    public class DirectorTasksModel: BaseModel
    {
        [PrimaryKey("task_id")]
        public int task_id { get; set; }
        [Column("director_id")]
        public int director_id { get; set; }
        [Column("manager_id")]
        public int manager_id { get; set; }
        [Column("title")]
        public string title { get; set; }
        [Column("description")]
        public string description { get; set; }
        [Column("status")]
        public string status { get; set; }
        [Column("priority")]
        public string priority { get; set; }
        [Column("due_date")]
        public DateTime? due_date { get; set; }
        [Column("created_at")]
        public DateTime created_at { get; set; }
        [Column("completed_at")]
        public DateTime completed_at { get; set; }
        [Column("is_read")]
        public bool is_read { get; set; }
        [Column("attachment_url")]
        public string attachment_url { get; set; }
        [Column("notes")]
        public string notes { get; set; }
    }
}
