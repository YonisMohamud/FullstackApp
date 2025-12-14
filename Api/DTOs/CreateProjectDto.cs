using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Api.DTOs
{
    public class CreateProjectDto
    {
        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public int UserId { get; set; }

        public IEnumerable<string> Tags { get; set; }
    }
}
