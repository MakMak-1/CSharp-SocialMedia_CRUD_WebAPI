namespace DAL.Repositories;

using DAL.Entities;
using DAL.Interfaces;
using System;

public class UnitOfWork : IUnitOfWork
{
    private readonly SocialNetworkContext _context;

    private UserRepository _userRepository;
    private MessageRepository _messageRepository;
    private FriendshipRepository _friendshipRepository;

    public UnitOfWork(SocialNetworkContext context)
    {
        _context = context;
    }

    public IRepository<User> Users
    {
        get
        {
            if (_userRepository == null)
                _userRepository = new UserRepository(_context);
            return _userRepository;
        }
    }

    public IRepository<Message> Messages
    {
        get
        {
            if (_messageRepository == null)
                _messageRepository = new MessageRepository(_context);
            return _messageRepository;
        }
    }

    public IRepository<Friendship> Friendships
    {
        get
        {
            if (_friendshipRepository == null)
                _friendshipRepository = new FriendshipRepository(_context);
            return _friendshipRepository;
        }
    }

    public void Save()
    {
        _context.SaveChanges();
    }

    private bool disposed = false;

    protected virtual void Dispose(bool disposing)
    {
        if (!this.disposed)
        {
            if (disposing)
            {
                _context.Dispose();
            }
        }
        this.disposed = true;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}