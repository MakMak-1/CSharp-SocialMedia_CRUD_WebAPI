namespace DAL.Entities;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Friendships")]
public class Friendship : BaseEntity
{
    public Friendship()
        : base()
    {
    }

    public Friendship(int id, int requesterId, int adreseeId, FriendshipStatus status)
        : base(id)
    {
        this.RequesterId = requesterId;
        this.AddresseeId = adreseeId;
        this.Status = status;
    }

    [Column("status")]
    public FriendshipStatus Status { get; set; }

    [ForeignKey("Requester")]
    [Column("requesterId")]
    public int RequesterId { get; set; }

    [ForeignKey("Addressee")]
    [Column("addresseeId")]
    public int AddresseeId { get; set; }

    public User Requester { get; set; }

    public User Addressee { get; set; }
}

public enum FriendshipStatus
{
    Pending = 0,
    Accepted = 1,
    Declined = 2
}