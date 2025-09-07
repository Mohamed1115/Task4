namespace task2;

public class Course
{
    public int CourseId;
    public string Title;
    public Instructor Instructor;

    public Course(int courseId, string title, Instructor instructor)
    {
        CourseId = courseId;
        Title = title;
        Instructor = instructor;
    }

    

    public string PrintDetails()
    {
        return $"Course ID: {CourseId}, Title: {Title}, Instructor: {Instructor.PrintDetails()}";
    }
    
}