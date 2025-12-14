using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly AppDbContext _db;

        public ProjectRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Project project)
        {
            await _db.Projects.AddAsync(project);
        }

        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            return await _db.Projects
                .Include(p => p.User)
                .Include(p => p.ProjectTags).ThenInclude(pt => pt.Tag)
                .ToListAsync();
        }

        public async Task<Project> GetByIdAsync(int id)
        {
            return await _db.Projects
                .Include(p => p.User)
                .Include(p => p.ProjectTags).ThenInclude(pt => pt.Tag)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public void Remove(Project project)
        {
            _db.Projects.Remove(project);
        }

        public void Update(Project project)
        {
            _db.Projects.Update(project);
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}
