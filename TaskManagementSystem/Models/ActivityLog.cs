namespace TaskManagementSystem.Models
{
    public class ActivityLog
    {
        public int ActivityLogId { get; set; }
        public string Action { get; set; }
        public DateTime TimeStamp { get; set; }
        public int ProjectId { get; set; }
        public Project Project { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
