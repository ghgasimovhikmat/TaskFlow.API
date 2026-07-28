using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Models;
using TaskFlow.Api.Services.IService;
using static TaskFlow.Api.DTOs.ProjectDtos;

namespace TaskFlow.Api.Services
{
    public class ProjectService : IProjectService
    {
        private readonly AppDbContext _db;

        public ProjectService(AppDbContext db)
        {
            _db = db;
        }
       public async Task<IEnumerable<ProjectResponse>> GetAllAsync(int userId)
        {
            return await _db.Projects
                 .Include(p=>p.Owner)
                 .Include(p=>p.Tasks)
                 .Where(p=>p.OwnerId== userId)
                 .OrderByDescending(p=>p.CreatedAt)
                 .AsQueryable()
                 .Select(p=>new ProjectResponse(p.Id, p.Name, p.Description, p.CreatedAt, p.OwnerId, p.Owner.Name, p.Tasks.Count))
                  .ToListAsync();
        }

        public async Task<ProjectResponse?> GetByIdAsync(int id, int userId)
        {
            var project = await _db.Projects
                   .Include(p => p.Owner)
                   .Include(p => p.Tasks)
                    .AsQueryable()
                    .FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == userId);

            if (project is null) return null;
            return new ProjectResponse(project.Id, project.Name, project.Description, project.CreatedAt, project.OwnerId, project.Owner.Name, project.Tasks.Count);
        }

        public async Task<ProjectResponse> CreateAsync(CreateProjectRequest request, int userId)
        {
            var project = new Project
            {
                Name = request.Name,
                Description = request.Description,
                OwnerId = userId
            };

            _db.Projects.Add(project);
            await _db.SaveChangesAsync();

            var owner = await _db.Users.AsQueryable().FirstAsync(u => u.Id == userId);

            return new ProjectResponse(project.Id, project.Name, project.Description, project.CreatedAt, project.OwnerId, owner.Name, 0);
        }

        public async Task<bool> UpdateAsync(int id, UpdateProjectRequest request, int userId)
        {
            var project = await _db.Projects.AsQueryable().FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == userId);
            if (project is null) return false;

            project.Name = request.Name;
            project.Description = request.Description;
            await _db.SaveChangesAsync();
            return true;
        }

        public  async Task<bool> DeleteAsync(int id, int userId)
        {
            var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == userId);

            if (project is null) return false;

            _db.Remove(project);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
