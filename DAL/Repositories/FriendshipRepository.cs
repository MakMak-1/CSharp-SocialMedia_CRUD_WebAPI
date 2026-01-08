namespace DAL.Repositories;
using DAL.Entities;

public class FriendshipRepository : BaseRepository<Friendship>
{
    public FriendshipRepository(SocialNetworkContext context) : base(context)
    {
    }
}
