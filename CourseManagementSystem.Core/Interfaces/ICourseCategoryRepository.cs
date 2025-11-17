using CourseManagementSystem.Core.Entities;
using CourseManagementSystem.Core.Interfaces;

public interface ICourseCategoryRepository : IRepository<CourseCategory>
{
    Task<CourseCategory> GetByNameAsync(string name);
    Task<IEnumerable<CourseCategory>> GetCategoriesWithCoursesAsync();
}