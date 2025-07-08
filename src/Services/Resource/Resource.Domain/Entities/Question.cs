using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Contracts.Domains;
using Resource.Domain.Enums;

namespace Resource.Domain.Entities
{
    public class Question : EntityBase<int>
    {
        public QuestionType QuestionType { get; set; } = QuestionType.MultipleChoice;

        [Required]
        public string Content { get; set; }

        [Required]
        public int OrderIndex { get; set; }

        [ForeignKey("Quiz")]
        public int QuizId { get; set; }

        // Navigation properties
        public virtual ICollection<Answer> Answers { get; set; } = new List<Answer>();
        public virtual Quiz Quiz { get; set; }
    }
}
