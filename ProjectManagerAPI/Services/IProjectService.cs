using ProjectManagerAPI.DTOs;
using ProjectManagerAPI.Helpers;

namespace ProjectManagerAPI.Services
{
    public interface IProjectService
    {
        Task<ProjectDTO> GetProjectByIdAsync(int id);
        Task<ProjectDTO> CreateProjectAsync(ProjectDTO projectDto);
        Task<ProjectDTO> UpdateProjectAsync(int id, ProjectDTO projectDto);
        Task<bool> DeleteProjectAsync(int id);
        Task<PagedResult<ProjectDTO>> GetPagedProjectsAsync(int pageNumber, int pageSize, string? search);
        Task<(int TotalCount, int CompletedCount, int InProgressCount, int NotStartedCount)> GetProjectStatusCountsAsync();
    }
}
