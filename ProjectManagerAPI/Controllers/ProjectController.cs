using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ProjectManagerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly Services.IProjectService _projectService;
        public ProjectController(Services.IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProjectById(int id)
        {
            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null)
            {
                return NotFound();
            }
            return Ok(project);
        }


        [HttpPost]
        public async Task<IActionResult> CreateProject([FromBody] DTOs.ProjectDTO projectDto)
        {
            var createdProject = await _projectService.CreateProjectAsync(projectDto);
            return CreatedAtAction(nameof(GetProjectById), new { id = createdProject.Id }, createdProject);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProject(int id,[FromBody] DTOs.ProjectDTO projectDto)
        {
            try
            {
                if(id != projectDto.Id)
                {
                    return BadRequest("Project ID mismatch");
                }
                var updatedProject = await _projectService.UpdateProjectAsync(id, projectDto);
                return Ok(updatedProject);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedProjects([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
        {
            var pagedProjects = await _projectService.GetPagedProjectsAsync(pageNumber, pageSize, search);
            return Ok(pagedProjects);
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetProjectStatusCounts()
        {
            var (totalCount, completedCount, inProgressCount, notStartedCount) = await _projectService.GetProjectStatusCountsAsync();
            var result = new
            {
                TotalCount = totalCount,
                CompletedCount = completedCount,
                InProgressCount = inProgressCount,
                NotStartedCount = notStartedCount
            };
            return Ok(result);
        }

        // DELETE: api/projects/5
        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _projectService.DeleteProjectAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}
