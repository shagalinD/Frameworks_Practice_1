namespace StudyTasksService.Models;

public class StudyTask
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Difficulty { get; set; } // Сложность от 1 до 5
    public DateTime CreatedAt { get; set; }
    public bool IsCompleted { get; set; }
}