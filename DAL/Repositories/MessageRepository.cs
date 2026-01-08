namespace DAL.Repositories;
using DAL.Entities;

public class MessageRepository : BaseRepository<Message>
{
    public MessageRepository(SocialNetworkContext context) : base(context)
    {
    }
}
