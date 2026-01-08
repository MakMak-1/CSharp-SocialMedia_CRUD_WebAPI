namespace BLL.Services;

using BLL.DTO;
using BLL.Infrastructure;
using BLL.Interfaces;
using BLL.Mappers;
using DAL.Entities;
using DAL.Interfaces;
using System.Collections.Generic;
using System.Linq;

public class FriendshipService : IFriendshipService
{
    private readonly IUnitOfWork _uow;

    public FriendshipService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public void SendInvite(int senderId, int receiverId)
    {
        // Basic validation
        if (senderId == receiverId)
            throw new ValidationException("You cannot send a friend request to yourself.");

        var receiver = _uow.Users.Get(receiverId);
        if (receiver == null)
            throw new ValidationException("The user you are trying to invite does not exist.");

        // Duplicate check
        var existingRelationship = _uow.Friendships.Find(f =>
            (f.RequesterId == senderId && f.AddresseeId == receiverId) ||
            (f.RequesterId == receiverId && f.AddresseeId == senderId)
        ).FirstOrDefault();

        if (existingRelationship != null)
        {
            if (existingRelationship.Status == FriendshipStatus.Accepted)
                throw new ValidationException("You are already friends with this user.");
            else
                throw new ValidationException("A pending request already exists between you and this user.");
        }

        // Create the entity
        var newFriendship = new Friendship
        {
            RequesterId = senderId,
            AddresseeId = receiverId,
            Status = FriendshipStatus.Pending
        };

        _uow.Friendships.Add(newFriendship);
        _uow.Save();
    }

    public void AcceptInvite(int friendshipId, int currentUserId)
    {
        var friendship = _uow.Friendships.Get(friendshipId);

        if (friendship == null)
            throw new ValidationException("Friend request not found.");

        // Only the person who RECEIVED the invite can accept it.
        if (friendship.AddresseeId != currentUserId)
            throw new ValidationException("You cannot accept a request that was not sent to you.");

        if (friendship.Status != FriendshipStatus.Pending)
            throw new ValidationException("This request has already been processed.");

        // Update state
        friendship.Status = FriendshipStatus.Accepted;

        _uow.Friendships.Update(friendship);
        _uow.Save();
    }

    public void DeleteFriendship(int friendshipId, int currentUserId)
    {
        var friendship = _uow.Friendships.Get(friendshipId);

        if (friendship == null)
            throw new ValidationException("Friendship not found.");

        // Only participants can delete a connection
        if (friendship.RequesterId != currentUserId && friendship.AddresseeId != currentUserId)
            throw new ValidationException("You are not authorized to delete this friendship.");

        // Hard delete 
        _uow.Friendships.Delete(friendshipId);
        _uow.Save();
    }

    public IEnumerable<FriendshipDTO> GetFriends(int userId)
    {
        // Find records where status is Accepted AND (I am requester OR I am addressee)
        var friendships = _uow.Friendships.Find(
            f => (f.RequesterId == userId || f.AddresseeId == userId) && f.Status == FriendshipStatus.Accepted,
            "Requester", "Addressee" // Critical: Load the User entities for the Mapper!
        );

        // Map to DTOs
        return friendships.Select(f => ObjectMapper.ToFriendshipDTO(f, userId)).ToList();
    }

    public IEnumerable<FriendshipDTO> GetPendingRequests(int userId)
    {
        // Find records where status is Pending AND (I am requester OR I am addressee)
        var requests = _uow.Friendships.Find(
            f => (f.RequesterId == userId || f.AddresseeId == userId) && f.Status == FriendshipStatus.Pending,
            "Requester", "Addressee"
        );

        return requests.Select(f => ObjectMapper.ToFriendshipDTO(f, userId)).ToList();
    }
}