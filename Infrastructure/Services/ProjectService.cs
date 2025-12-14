using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Entities;
using Infrastructure.Repositories;

namespace Infrastructure.Services
{
    public class ProjectService
    {
        private readonly IProjectRepository _repo;

        public ProjectService(IProjectRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Project> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Project> CreateAsync(Project project, IEnumerable<string> tagNames)
        {
            // simple tag handling: create tags that don't exist
            project.ProjectTags = tagNames.Distinct().Select(n => new ProjectTag { Tag = new Tag { Name = n } }).ToList();

            await _repo.AddAsync(project);
            await _repo.SaveChangesAsync();
            return project;
        }

        public async Task UpdateAsync(Project project, IEnumerable<string> tagNames)
        {
            // Replace tags simply
            project.ProjectTags = tagNames.Distinct().Select(n => new ProjectTag { Tag = new Tag { Name = n } }).ToList();
            _repo.Update(project);
            await _repo.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing != null)
            {
                _repo.Remove(existing);
                await _repo.SaveChangesAsync();
            }
        }
    }
}
