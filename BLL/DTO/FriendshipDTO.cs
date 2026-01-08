namespace BLL.DTO;

public class FriendshipDTO
{
    public int Id { get; set; }

    public int FriendId { get; set; }
    public string FriendName { get; set; }
    public string FriendEmail { get; set; }

    public string Status { get; set; } // "Pending", "Accepted", "Declined"

    // for the PL to know which person has to accept / reject the friendship
    public bool IsInitiatedByMe { get; set; }
}