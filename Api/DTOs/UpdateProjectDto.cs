using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Api.DTOs
{
    public class UpdateProjectDto
    {
        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public IEnumerable<string> Tags { get; set; }
    }
}
