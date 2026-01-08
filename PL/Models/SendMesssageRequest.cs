namespace PL.Models;
using System.ComponentModel.DataAnnotations;

public class SendMessageRequest
{
    [Required]
    public int SenderId { get; set; } 

    [Required]
    public int ReceiverId { get; set; }

    [Required]
    public string Text { get; set; }
}