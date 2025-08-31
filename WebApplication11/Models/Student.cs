namespace WebApplication11.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Course? Course { set; get; }
        public int? CourseId { get; set; }
     }
}
