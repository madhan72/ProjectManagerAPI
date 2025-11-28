using Microsoft.EntityFrameworkCore;
using ProjectManagerAPI.Data;
using ProjectManagerAPI.DTOs;
using ProjectManagerAPI.Helpers;
using ProjectManagerAPI.Model;

namespace ProjectManagerAPI.Services
{
    public class ProjectService : IProjectService
    {
        private readonly AppDbContext dbContext;
        public ProjectService(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<ProjectDTO> CreateProjectAsync(ProjectDTO projectDto)
        {
            var project = new Project
            {
                ProjectName = projectDto.ProjectName,
                ModuleName = projectDto.ModuleName,
                StakeHolder = projectDto.StakeHolder,
                StartDate = projectDto.StartDate,
                EndDate = projectDto.EndDate,
                Status = projectDto.Status
            };

            dbContext.Projects.Add(project);
            await dbContext.SaveChangesAsync();
            projectDto.Id = project.ProjectId;
            return projectDto;
        }

        public Task<bool> DeleteProjectAsync(int id)
        {
            var project = dbContext.Projects.FirstOrDefault(p => p.ProjectId == id);
            if (project == null)
            {
                throw new KeyNotFoundException("Project not found");
            }
            dbContext.Projects.Remove(project);
            return dbContext.SaveChangesAsync().ContinueWith(t => t.Result > 0);
        }

        public async Task<PagedResult<ProjectDTO>> GetPagedProjectsAsync(int pageNumber, int pageSize, string? search)
        {
            var query = dbContext.Projects.AsNoTracking();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.ProjectName.Contains(search) || p.ModuleName.Contains(search) || p.StakeHolder.Contains(search));
            }

            var totalCount = await query.CountAsync();

            var projects = query
                .OrderBy(p => p.ProjectId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProjectDTO
                {
                    Id = p.ProjectId,
                    ProjectName = p.ProjectName,
                    ModuleName = p.ModuleName,
                    StakeHolder = p.StakeHolder,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    Status = p.Status
                })
                .ToList();

            var pagedResult = new PagedResult<ProjectDTO>
            {
                Items = projects,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            return pagedResult;
        }

        public async Task<ProjectDTO> GetProjectByIdAsync(int id)
        {
            var query = dbContext.Projects.FirstOrDefault(p => p.ProjectId == id);
            if (query == null)
            {
                throw new KeyNotFoundException("Project not found");
            } 

            var projectDto = new ProjectDTO
            {
                Id = query.ProjectId,
                ProjectName = query.ProjectName,
                ModuleName = query.ModuleName,
                StakeHolder = query.StakeHolder,
                StartDate = query.StartDate,
                EndDate = query.EndDate,
                Status = query.Status
            };

            return projectDto;
        }

        public async Task<(int TotalCount, int CompletedCount, int InProgressCount, int NotStartedCount)> GetProjectStatusCountsAsync()
        {
            var totalCount = await dbContext.Projects.CountAsync();
            var completedCount = await dbContext.Projects.CountAsync(p => p.Status == (int)ProjectStatus.Completed);
            var inProgressCount = await dbContext.Projects.CountAsync(p => p.Status == (int)ProjectStatus.InProgress);
            var notStartedCount = await dbContext.Projects.CountAsync(p => p.Status == (int)ProjectStatus.NotStarted);

            return (totalCount, completedCount, inProgressCount, notStartedCount);
        }

        public async Task<ProjectDTO> UpdateProjectAsync(int id, ProjectDTO projectDto)
        {
            var project = dbContext.Projects.FirstOrDefault(p => p.ProjectId == id);

            if (project == null)
            {
                throw new KeyNotFoundException("Project not found");
            }

            project.ProjectName = projectDto.ProjectName;
            project.ModuleName = projectDto.ModuleName;
            project.StakeHolder = projectDto.StakeHolder;
            project.StartDate = projectDto.StartDate;
            project.EndDate = projectDto.EndDate;
            project.Status = projectDto.Status;
            await dbContext.SaveChangesAsync();
            return projectDto;
        }
    }
}
