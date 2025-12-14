using System.Collections.Generic;

namespace Api.DTOs
{
    public class ProjectDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string UserName { get; set; }
        public IEnumerable<string> Tags { get; set; }
    }
}
