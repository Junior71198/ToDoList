namespace ToDoList.Models
{
    public class ToDoTask
    {
        public int Id { get; set; }
      
        public string Title { get; set; }
        public string Description { get; set; }

        public DateOnly DeadLine { get; set; }

        public string FileName { get; set; }
    }
}
