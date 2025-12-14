using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Entities;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Moq;
using Xunit;

namespace Tests
{
    public class ProjectServiceTests
    {
        private ProjectService CreateService(Mock<IProjectRepository> mock)
        {
            return new ProjectService(mock.Object);
        }

        private Project SampleProject() => new Project { Id = 1, Title = "P1", Description = "D", UserId = 1 };

        [Fact]
        public async Task GetAll_ReturnsProjects()
        {
            var mock = new Mock<IProjectRepository>();
            mock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Project> { SampleProject() });
            var svc = CreateService(mock);

            var res = await svc.GetAllAsync();

            Assert.Single(res);
        }

        [Fact]
        public async Task GetById_ReturnsProject_WhenExists()
        {
            var mock = new Mock<IProjectRepository>();
            mock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(SampleProject());
            var svc = CreateService(mock);

            var res = await svc.GetByIdAsync(1);

            Assert.NotNull(res);
            Assert.Equal(1, res.Id);
        }

        [Fact]
        public async Task CreateAsync_AddsProjectAndSaves()
        {
            var mock = new Mock<IProjectRepository>();
            mock.Setup(r => r.AddAsync(It.IsAny<Project>())).Returns(Task.CompletedTask).Verifiable();
            mock.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask).Verifiable();
            var svc = CreateService(mock);

            var created = await svc.CreateAsync(SampleProject(), new List<string>{"tag1"});

            mock.Verify(r => r.AddAsync(It.IsAny<Project>()), Times.Once);
            mock.Verify(r => r.SaveChangesAsync(), Times.Once);
            Assert.Equal("P1", created.Title);
        }

        [Fact]
        public async Task UpdateAsync_UpdatesProjectAndSaves()
        {
            var mock = new Mock<IProjectRepository>();
            mock.Setup(r => r.Update(It.IsAny<Project>())).Verifiable();
            mock.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask).Verifiable();
            var svc = CreateService(mock);

            await svc.UpdateAsync(SampleProject(), new List<string>{"t1","t2"});

            mock.Verify(r => r.Update(It.IsAny<Project>()), Times.Once);
            mock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_RemovesExisting()
        {
            var mock = new Mock<IProjectRepository>();
            mock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(SampleProject());
            mock.Setup(r => r.Remove(It.IsAny<Project>())).Verifiable();
            mock.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask).Verifiable();
            var svc = CreateService(mock);

            await svc.DeleteAsync(1);

            mock.Verify(r => r.Remove(It.IsAny<Project>()), Times.Once);
            mock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_DoesNothing_WhenNotFound()
        {
            var mock = new Mock<IProjectRepository>();
            mock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync((Project)null);
            var svc = CreateService(mock);

            await svc.DeleteAsync(2);

            mock.Verify(r => r.Remove(It.IsAny<Project>()), Times.Never);
        }

        [Fact]
        public async Task CreateAsync_TrimsDuplicateTags()
        {
            var mock = new Mock<IProjectRepository>();
            mock.Setup(r => r.AddAsync(It.IsAny<Project>())).Returns(Task.CompletedTask);
            mock.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);
            var svc = CreateService(mock);

            var project = SampleProject();
            var created = await svc.CreateAsync(project, new List<string>{"a","a","b"});

            var tags = created.ProjectTags.Select(pt => pt.Tag.Name).ToList();
            Assert.Equal(2, tags.Count);
        }

        [Fact]
        public void Mapping_ProjectDto_Mapping_Placeholder()
        {
            // This is a placeholder test to indicate mapping should be validated in integration tests.
            Assert.True(true);
        }
    }
}
