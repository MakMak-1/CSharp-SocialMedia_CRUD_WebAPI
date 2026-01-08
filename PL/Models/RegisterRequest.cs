namespace PL.Models;
using System.ComponentModel.DataAnnotations; // Handy for basic UI validation

public class RegisterRequest
{
    [Required]
    public string Username { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Password { get; set; }
}