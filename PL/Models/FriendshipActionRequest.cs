namespace PL.Models;
using System.ComponentModel.DataAnnotations;

public class FriendshipActionRequest
{
    [Required]
    public int FriendshipId { get; set; }

    [Required]
    public int CurrentUserId { get; set; }
}