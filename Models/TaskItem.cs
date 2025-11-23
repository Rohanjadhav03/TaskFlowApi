namespace TaskFlowWebApi.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public string Category { get; set; } = "";

        public string Priority { get; set; } = "";

        public string Status { get; set; } = "Pending";

        public DateTime DueDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // foreign key
        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
