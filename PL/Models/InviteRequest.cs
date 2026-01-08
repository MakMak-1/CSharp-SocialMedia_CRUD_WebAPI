namespace PL.Models;
using System.ComponentModel.DataAnnotations;

public class InviteRequest
{
    [Required]
    public int SenderId { get; set; }

    [Required]
    public int ReceiverId { get; set; }
}