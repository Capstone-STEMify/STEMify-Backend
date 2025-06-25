using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Contracts.Domains;

namespace Resource.Domain.Entities
{
    public class Answer : EntityBase<int>
    {
        [Required]
        public string Content { get; set; }

        [Required]
        public bool IsCorrect { get; set; }

        [ForeignKey("Question")]
        public int QuestionId { get; set; }

        public virtual Question Question { get; set; }
    }
}
