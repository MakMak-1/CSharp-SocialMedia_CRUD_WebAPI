namespace BLL.Services;

using BLL.DTO;
using BLL.Interfaces;
using BLL.Infrastructure;
using BLL.Mappers;
using DAL.Interfaces;
using DAL.Entities;
using System.Collections.Generic;
using System.Linq;

public class UserService : IUserService
{
    private readonly IUnitOfWork _uow;

    public UserService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public void Register(UserDTO userDto)
    {
        // Validate Input
        if (string.IsNullOrEmpty(userDto.Email))
            throw new ValidationException("Email is required", "Email");

        if (string.IsNullOrEmpty(userDto.Password))
            throw new ValidationException("Password is required", "Password");

        // Check for Duplicates
        var existingUser = _uow.Users.Find(u => u.Email == userDto.Email).FirstOrDefault();

        if (existingUser != null)
        {
            throw new ValidationException("A user with this email already exists", "Email");
        }

        // Map to Entity
        User newUser = ObjectMapper.ToUserEntity(userDto);

        // Save to Database
        _uow.Users.Add(newUser);
        _uow.Save();
    }

    public UserDTO Login(string email, string password)
    {
        // Find the user
        var user = _uow.Users.Find(u => u.Email == email).FirstOrDefault();

        // Validate Credentials
        // Note: In a real app, we should verify hash here. For this lab, strictly string comparison.
        if (user == null || user.Password != password)
        {
            return null; // Return null on failure (as per Interface contract)
        }

        // Map to DTO
        return ObjectMapper.ToUserDTO(user);
    }

    public UserDTO GetUserById(int id)
    {
        var user = _uow.Users.Get(id);

        if (user == null)
            throw new ValidationException("User not found", "");

        return ObjectMapper.ToUserDTO(user);
    }

    public IEnumerable<UserDTO> SearchUsers(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return new List<UserDTO>();

        // We look for matches in Name OR Email
        var users = _uow.Users.Find(u =>
            u.Username.Contains(query) ||
            u.Email.Contains(query)
        );

        // Map results
        return users.Select(u => ObjectMapper.ToUserDTO(u)).ToList();
    }

    public void UpdateUsername(int userId, string newUsername)
    {
        var user = _uow.Users.Get(userId);

        if (user == null)
            throw new ValidationException("User not found", "");

        user.Username = newUsername;

        _uow.Users.Update(user);
        _uow.Save();
    }
}