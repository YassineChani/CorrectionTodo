using CorrectionTodo.Enums;
using System.ComponentModel.DataAnnotations;

namespace CorrectionTodo.ViewModels.Todo
{
    public class TodoEditVM
    {
        public int Id { get; set; }

        [Required]
        public string Libelle { get; set; }

        public string Description { get; set; }

        public State State { get; set; }
    }
}
