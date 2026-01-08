namespace BLL.Interfaces;

using BLL.DTO;
using System.Collections.Generic;
using BLL.Infrastructure;

public interface IFriendshipService
{
    /// <summary>
    /// Sends an invitation from one user to another.
    /// </summary>
    /// <param name="senderId">The unique identifier of the user sending the invitation.</param>
    /// <param name="receiverId">The unique identifier of the user receiving the invitation.</param>
    /// <exception cref="ValidationException">Thrown if the users are already friends or if an invitation already exists.</exception>
    void SendInvite(int senderId, int receiverId);

    /// <summary>
    /// Accepts a pending friendship invitation.
    /// </summary>
    /// <param name="friendshipId">The unique identifier of the friendship invitation to accept.</param>
    /// <param name="currentUserId">The unique identifier of the user accepting the invitation.</param>
    /// <exception cref="ValidationException">Thrown if the invitation does not exist or is not for the current user.</exception>
    void AcceptInvite(int friendshipId, int currentUserId);

    /// <summary>
    /// Deletes an existing friendship or declines a pending friend request.
    /// </summary>
    /// <param name="friendshipId">The unique identifier of the friendship to delete.</param>
    /// <param name="currentUserId">The unique identifier of the user performing the operation. This ensures the user has the appropriate
    /// permissions.</param>
    /// <exception cref="ValidationException">Thrown if the friendship does not exist or the user is not authorized to delete it.</exception>
    void DeleteFriendship(int friendshipId, int currentUserId);

    /// <summary>
    /// Retrieves a collection of accepted friends for the specified user.
    /// </summary>
    /// <remarks>This method only includes friends whose friendship status is marked as accepted. Pending or
    /// rejected friendships are excluded.</remarks>
    /// <param name="userId">The unique identifier of the user whose accepted friends are to be retrieved.</param>
    /// <returns>An <see cref="IEnumerable{T}"/> of <see cref="FriendshipDTO"/> objects representing the user's accepted friends.
    /// The collection will be empty if the user has no accepted friends.</returns>
    /// <exception cref="ValidationException">Thrown if the user ID does not correspond to an existing user.</exception>
    IEnumerable<FriendshipDTO> GetFriends(int userId);

    /// <summary>
    /// Retrieves a collection of pending friendship requests for the specified user.
    /// </summary>
    /// <remarks>The returned collection includes both sent and received pending requests. The
    /// <c>IsInitiatedByMe</c> flag can be used to differentiate between requests initiated by the user and those
    /// received from others.</remarks>
    /// <param name="userId">The unique identifier of the user whose pending requests are to be retrieved.</param>
    /// <returns>An <see cref="IEnumerable{T}"/> of <see cref="FriendshipDTO"/> objects representing the pending friendship
    /// requests. Each DTO includes the <c>IsInitiatedByMe</c> flag, which indicates whether the request was initiated
    /// by the user.</returns>
    /// <exception cref="ValidationException">Thrown if the user ID does not correspond to an existing user.</exception>"
    IEnumerable<FriendshipDTO> GetPendingRequests(int userId);
}