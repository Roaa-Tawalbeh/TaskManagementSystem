namespace TaskManagementSystem.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string  Name { get; set; }
        public string ColorHex { get; set; }

        public ICollection<Project> Projects { get; set; }
    }
}
