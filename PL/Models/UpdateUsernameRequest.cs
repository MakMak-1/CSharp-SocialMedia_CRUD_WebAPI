namespace PL.Models;
using System.ComponentModel.DataAnnotations;

public class UpdateUsernameRequest
{
    [Required]
    [MinLength(3)] 
    public string NewUsername { get; set; }
}