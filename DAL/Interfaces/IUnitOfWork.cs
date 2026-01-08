namespace DAL.Interfaces;
using DAL.Entities;
using System;

public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<Message> Messages { get; }
    IRepository<Friendship> Friendships { get; }

    void Save();
}