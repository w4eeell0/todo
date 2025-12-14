namespace todo.Models
{
    public class Todo
    {
        public string Title { get; set; }
        public string? Desc { get; set; }
        public DateTime DateLimit { get; set; }
        public Enums.State State { get; set; } = Enums.State.Todo;
    }
}
