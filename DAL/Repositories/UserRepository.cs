namespace DAL.Repositories;
using DAL.Entities;

public class UserRepository : BaseRepository<User>
{
    public UserRepository(SocialNetworkContext context) : base(context)
    {
    }
}
