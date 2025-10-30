using Infrastructure.Data;
using Model.Entities;
using Services.Interfaces.Repository;

namespace Infrastructure.Repositories;

/// <summary>
/// Provides operations for managing groups.
/// </summary>
public class GroupRepository : Repository<Group>, IGroupRepository
{
    public GroupRepository(AppDbContext db) : base(db)
    {
    }
}
