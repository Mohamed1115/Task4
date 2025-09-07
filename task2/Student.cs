namespace task2;

public class Student
{
    public int? StudentID { get; set; }
    public string? Name { get; set; }
    public int? Age { get; set; }
    public List<Course> Courses { get; set; }

    public Student(int? studentID, string? name, int? age, List<Course>? courses)
    {
        StudentID = studentID;
        Name = name;
        Age = age;
        Courses = courses ?? new List<Course>();
    }
    public Student(int? studentID, string? name, int? age)
        : this(studentID, name, age, null) { }

    public bool Enroll(Course course)
    {
        if (Courses.Contains(course))
            return false;

        Courses.Add(course);
        return true;
    }

    public string PrintDetails()
    {
        return $"Name: {Name}:" +
               $"ID: {StudentID}:" +
               $"Age: {Age}:" +
               $"Courses: {Courses.Count}";
    }
}