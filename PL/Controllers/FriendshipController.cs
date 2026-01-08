namespace PL.Controllers;

using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using PL.Models;

[ApiController]
[Route("api/[controller]")]
public class FriendshipController : ControllerBase
{
    private readonly IFriendshipService _friendshipService;

    public FriendshipController(IFriendshipService friendshipService)
    {
        _friendshipService = friendshipService;
    }

    // POST: api/friendship/invite
    [HttpPost("invite")]
    public IActionResult SendInvite([FromBody] InviteRequest request)
    {
        _friendshipService.SendInvite(request.SenderId, request.ReceiverId);
        return StatusCode(StatusCodes.Status201Created, new { message = "Friend request sent." });
    }

    // POST: api/friendship/accept
    [HttpPost("accept")]
    public IActionResult AcceptInvite([FromBody] FriendshipActionRequest request)
    {
        // We need 'CurrentUserId' to verify security (so you can't accept for someone else)
        _friendshipService.AcceptInvite(request.FriendshipId, request.CurrentUserId);
        return Ok(new { message = "Friend request accepted!" });
    }

    // DELETE: api/friendship/5?currentUserId=2
    [HttpDelete("{friendshipId}")]
    public IActionResult DeleteFriendship([FromRoute] int friendshipId, [FromQuery] int currentUserId)
    {
        _friendshipService.DeleteFriendship(friendshipId, currentUserId);
        return NoContent();
    }

    // GET: api/friendship/friends/5
    [HttpGet("friends/{userId}")]
    public IActionResult GetFriends(int userId)
    {
        var friends = _friendshipService.GetFriends(userId);
        return Ok(friends);
    }

    // GET: api/friendship/requests/5
    [HttpGet("requests/{userId}")]
    public IActionResult GetPendingRequests(int userId)
    {
        var requests = _friendshipService.GetPendingRequests(userId);
        return Ok(requests);
    }
}