namespace WebApplication11.Models;

public class Course
{
    public int Id { set; get; }
    public string Name { set; get; }
    public virtual ICollection<Student>? Students { set; get; }
}