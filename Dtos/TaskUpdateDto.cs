namespace TaskFlowWebApi.Dtos
{
    public class TaskUpdateDto
    {
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Category { get; set; } = "";
        public string Priority { get; set; } = "";
        public string Status { get; set; } = "";   // Pending / InProgress / Done
        public DateTime DueDate { get; set; }
    }
}
