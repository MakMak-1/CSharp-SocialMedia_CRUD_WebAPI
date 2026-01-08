namespace BLL.Services;

using BLL.DTO;
using BLL.Infrastructure;
using BLL.Interfaces;
using BLL.Mappers;
using DAL.Entities;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

public class MessageService : IMessageService
{
    private readonly IUnitOfWork _uow; 

    public MessageService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public void SendMessage(MessageDTO messageDto)
    {
        // Validate Input
        if (string.IsNullOrWhiteSpace(messageDto.Text))
            throw new ValidationException("Message text cannot be empty.", "Text");

        if (messageDto.Text.Length > 4000) 
            throw new ValidationException("Message is too long.", "Text");

        // Validate Sender and Receiver
        // We assume SenderId comes from the logged-in user (Controller), so it's likely valid.
        // We MUST check if the Receiver exists.
        var receiver = _uow.Users.Get(messageDto.ReceiverId);
        if (receiver == null)
            throw new ValidationException("Receiver not found.", "ReceiverId");

        // Self-messaging check
        if (messageDto.SenderId == messageDto.ReceiverId)
            throw new ValidationException("You cannot send a message to yourself.");

        // Friendship Rule
        // Check if an ACCEPTED friendship exists in either direction
        // (A -> B) OR (B -> A)
        var areFriends = _uow.Friendships.Find(f =>
            f.Status == FriendshipStatus.Accepted &&
            ((f.RequesterId == messageDto.SenderId && f.AddresseeId == messageDto.ReceiverId) ||
             (f.RequesterId == messageDto.ReceiverId && f.AddresseeId == messageDto.SenderId))
        ).Any();

        if (!areFriends)
        {
            throw new ValidationException("You can only send messages to your friends.");
        }

        // Map to Entity
        var message = ObjectMapper.ToMessageEntity(messageDto);

        // Ensure the timestamp is set server-side
        message.DateSent = DateTime.Now;

        // Save
        _uow.Messages.Add(message);
        _uow.Save();
    }

    public IEnumerable<MessageDTO> GetDialog(int userId1, int userId2)
    {
        // Get messages where (Sender=U1 AND Receiver=U2) OR (Sender=U2 AND Receiver=U1)
        // We use the "params string[]" feature we added to BaseRepository to load Sender info
        var messages = _uow.Messages.Find(
            m => (m.SenderId == userId1 && m.ReceiverId == userId2) ||
                 (m.SenderId == userId2 && m.ReceiverId == userId1),
            "Sender"
        );

        // Sort by Date
        var sortedMessages = messages.OrderBy(m => m.DateSent);

        // Map to DTOs
        return sortedMessages.Select(m => ObjectMapper.ToMessageDTO(m)).ToList();
    }
}