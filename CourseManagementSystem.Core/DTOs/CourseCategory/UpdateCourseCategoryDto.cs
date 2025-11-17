using System.ComponentModel.DataAnnotations;
namespace CourseManagementSystem.Core.DTOs.CourseCategory;

public class UpdateCourseCategoryDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; }
}