namespace BLL.DTO;

public class MessageDTO
{
    public int Id { get; set; }
    public string Text { get; set; }
    public DateTime DateSent { get; set; }

    // We store IDs for logic...
    public int SenderId { get; set; }
    public int ReceiverId { get; set; }

    // ...and Names for display (so the UI doesn't have to fetch them separately)
    public string SenderName { get; set; }
}