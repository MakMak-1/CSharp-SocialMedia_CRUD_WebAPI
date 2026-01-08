namespace DAL.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Users")]
public class User : BaseEntity
{
    public User()
        : base()
    {
        // Initialize lists to prevent NullReferenceException
        this.SentFriendRequests = new List<Friendship>();
        this.ReceivedFriendRequests = new List<Friendship>();
        this.SentMessages = new List<Message>();
        this.ReceivedMessages = new List<Message>();
    }

    public User(int id, string username, string email, string password)
        : base(id)
    {
        this.Username = username;
        this.Email = email;
        this.Password = password;

        // Initialize lists to prevent NullReferenceException
        this.SentFriendRequests = new List<Friendship>();
        this.ReceivedFriendRequests = new List<Friendship>();
        this.SentMessages = new List<Message>();
        this.ReceivedMessages = new List<Message>();
    }

    [Column("username")]
    public string Username { get; set; }

    [Column("email")]
    public string Email { get; set; }

    [Column("password")]
    public string Password { get; set; }

    // For Friendships
    [InverseProperty("Requester")]
    public virtual ICollection<Friendship> SentFriendRequests { get; set; }

    [InverseProperty("Addressee")]
    public virtual ICollection<Friendship> ReceivedFriendRequests { get; set; }

    // For Messages
    [InverseProperty("Sender")]
    public virtual ICollection<Message> SentMessages { get; set; }

    [InverseProperty("Receiver")]
    public virtual ICollection<Message> ReceivedMessages { get; set; }
}
