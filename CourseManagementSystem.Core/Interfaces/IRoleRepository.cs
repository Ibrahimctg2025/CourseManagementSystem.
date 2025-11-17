using CourseManagementSystem.Core.Entities;
using CourseManagementSystem.Core.Interfaces;

public interface IRoleRepository : IRepository<Role>
{
    Task<Role> GetByNameAsync(string roleName);
}