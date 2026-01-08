namespace DAL.Entities;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Messages")]
public class Message : BaseEntity
{
    public Message()
        : base()
    {
    }

    public Message(int id, string text, DateTime dateSent, int senderId, int receiverId)
        : base(id)
    { 
        this.Text = text;
        this.DateSent = dateSent;
        this.SenderId = senderId;
        this.ReceiverId = receiverId;
    }

    [Column("text")]
    public string Text { get; set; }

    [Column("dateSent")]
    public DateTime DateSent { get; set; }

    [ForeignKey("Sender")]
    [Column("senderId")]
    public int SenderId { get; set; }

    [ForeignKey("Receiver")]
    [Column("receiverId")]
    public int ReceiverId { get; set; }

    public User Sender { get; set; }

    public User Receiver { get; set; }
}