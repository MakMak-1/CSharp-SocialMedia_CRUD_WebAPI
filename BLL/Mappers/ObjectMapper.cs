using BLL.DTO;
using DAL.Entities;

namespace BLL.Mappers
{
    public static class ObjectMapper
    {
        public static UserDTO ToUserDTO(User user)
        {
            return new UserDTO
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email
                // We don't map the password back to the UI
            };
        }

        public static MessageDTO ToMessageDTO(Message message)
        {
            return new MessageDTO
            {
                Id = message.Id,
                Text = message.Text,
                DateSent = message.DateSent,
                SenderId = message.SenderId,
                ReceiverId = message.ReceiverId,
                // Handle potential nulls if .Include() wasn't used
                SenderName = message.Sender?.Username ?? "Unknown"
            };
        }

        public static FriendshipDTO ToFriendshipDTO(Friendship friendship, int currentUserId)
        {
            // Determine if the current user is the one who sent the request
            bool isRequester = friendship.RequesterId == currentUserId;

            var friend = isRequester ? friendship.Addressee : friendship.Requester;

            // Handle potential null friend 
            if (friend == null)
            {
                throw new Exception(
                    $"Unable to map Friendship {friendship.Id} to DTO. " +
                    "The related User entity (Friend) is null. " +
                    "Did you forget to use .Include() in the Repository?");
            }

            return new FriendshipDTO
            {
                Id = friendship.Id,
                FriendId = friend.Id,
                FriendName = friend.Username,
                FriendEmail = friend.Email,
                Status = friendship.Status.ToString(),

                // LOGIC: If I am the Requester, then I initiated it.
                IsInitiatedByMe = isRequester
            };
        }

        public static User ToUserEntity(UserDTO dto)
        {
            return new User
            {
                Username = dto.Username,
                Email = dto.Email,
                Password = dto.Password // For this lab we will store the password in plain text
            };
        }

        public static Message ToMessageEntity(MessageDTO dto)
        {
            return new Message
            {
                // Id is usually 0 for new items (DB generates it)
                Text = dto.Text,
                DateSent = dto.DateSent,
                SenderId = dto.SenderId,
                ReceiverId = dto.ReceiverId
            };
        }
    }
}