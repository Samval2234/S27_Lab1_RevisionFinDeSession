using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="NameRequired")]
        [StringLength(64, MinimumLength = 4, ErrorMessage = "RangeValidation")]
        [DisplayName("Name")]
        public string Name { get; set; }


        [Required(ErrorMessage = "CommentsRequired")]
        [StringLength(1024, MinimumLength = 10, ErrorMessage = "CommentRangeValidation")]
        [DisplayName("Comments")]
        public string Comments { get; set; }
        public DateTime? CompletionDate { get; set; }

        public int ProjetId { get; set; }


        [ForeignKey("ProjetId")]
        public Project? Project { get; set; }
    }
}
