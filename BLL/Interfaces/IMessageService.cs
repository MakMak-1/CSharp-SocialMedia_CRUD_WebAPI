namespace BLL.Interfaces;

using BLL.DTO;
using System.Collections.Generic;
using BLL.Infrastructure;

public interface IMessageService
{
    /// <summary>
    /// Sends a message to the specified recipient.
    /// </summary>
    /// <remarks>This method validates the message content and recipient details before sending. Ensure that
    /// all required fields in the <paramref name="messageDto"/> are populated and meet the expected
    /// constraints.</remarks>
    /// <param name="messageDto">The message data transfer object containing the message content, recipient information, and other metadata.
    /// Cannot be null.</param>
    /// <exception cref="ValidationException">Thrown if the message data is invalid, such as empty text or non-existent receiver.</exception>
    void SendMessage(MessageDTO messageDto);

    /// <summary>
    /// Retrieves the conversation history between two specified users.
    /// </summary>
    /// <remarks>The method assumes that the provided user IDs are valid and correspond to existing users. 
    /// Ensure that the caller has appropriate permissions to access the conversation history.</remarks>
    /// <param name="userId1">The unique identifier of the first user.</param>
    /// <param name="userId2">The unique identifier of the second user.</param>
    /// <returns>An <see cref="IEnumerable{T}"/> of <see cref="MessageDTO"/> objects representing the messages exchanged between
    /// the two users,  sorted by the date they were sent in ascending order. Returns an empty collection if no messages
    /// exist between the users.</returns>
    IEnumerable<MessageDTO> GetDialog(int userId1, int userId2);
}