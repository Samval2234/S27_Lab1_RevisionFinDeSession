using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        public int Id { get; set; }
        [Required]
        [StringLength(64, MinimumLength = 4)]
        public string Name { get; set; }
        [Required]
        [StringLength(1024, MinimumLength = 10)]
        public string Comments { get; set; }
        public DateTime? CompletionDate { get; set; }
        public int ProjetId { get; set; }

        public Project? Project { get; set; }
    }
}
