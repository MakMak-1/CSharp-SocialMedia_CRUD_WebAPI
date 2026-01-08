namespace DAL.Entities;
using System.ComponentModel.DataAnnotations.Schema;

public abstract class BaseEntity
{
    protected BaseEntity(int id)
    {
        this.Id = id;
    }

    protected BaseEntity()
    {
        this.Id = 0;
    }

    [Column("id")]
    public int Id { get; set; }
}
