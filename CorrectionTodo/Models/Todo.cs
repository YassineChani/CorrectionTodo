using CorrectionTodo.Enums;

namespace CorrectionTodo.Models
{
    public class Todo
    {
        public int Id { get; set; }
        public string Libelle { get; set; }
        public string Description { get; set; }
        public State State { get; set; }
    }
}
