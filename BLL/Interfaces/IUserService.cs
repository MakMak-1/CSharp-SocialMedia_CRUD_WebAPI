namespace BLL.Interfaces;

using BLL.DTO;
using System.Collections.Generic;
using BLL.Infrastructure;

public interface IUserService
{
    /// <summary>
    /// Registration logic
    /// </summary>
    /// <param name="userDto"></param>
    /// <exception cref="ValidationException">Thrown if email already exists</exception>"
    void Register(UserDTO userDto);

    /// <summary>
    /// Used for login
    /// </summary>
    /// <param name="email"></param>
    /// <param name="password"></param>
    /// <returns>A <see cref="UserDTO"/> object containing the user's details upon success; otherwise, <see
    /// langword="null"/>.</returns>
    /// <exception cref="ValidationException">Thrown if email or password have invalid format.</exception>
    UserDTO Login(string email, string password);

    /// <summary>
    /// Retrieves the user information for the specified user ID.
    /// </summary>
    /// <remarks>This method is typically used to display user profile information. Ensure the user ID
    /// provided is valid and exists in the system.</remarks>
    /// <param name="id">The unique identifier of the user to retrieve.</param>
    /// <returns>A <see cref="UserDTO"/> object containing the user's details if the user is found; otherwise, <see
    /// langword="null"/>.</returns>
    UserDTO GetUserById(int id);

    /// <summary>
    /// Searches for users whose name or email matches the specified query.
    /// </summary>
    /// <param name="query">The search term to match against user names or email addresses. Cannot be null or empty.</param>
    /// <returns>A collection of <see cref="UserDTO"/> objects representing the users that match the query.  The collection will
    /// be empty if no matches are found.</returns>
    IEnumerable<UserDTO> SearchUsers(string query);

    void UpdateUsername(int userId, string newUsername);
}