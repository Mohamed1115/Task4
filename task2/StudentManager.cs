namespace task2;

public class StudentManager
{
    private List<Student> Students{get;set;} = new List<Student>();
    private List<Course> Courses{get;set;} = new List<Course>();
    private List<Instructor> Instructors{get;set;}  = new List<Instructor>();
    
    public StudentManager(List<Student> students, List<Course> courses, List<Instructor> instructors)
    {
        Students = students;
        Courses = courses;
        Instructors = instructors;
    }


    public bool AddStudent(Student student)
    {
        if (Students.Contains(student))
        {
            return false;
        }
        Students.Add(student);
        return true;
    }

    public bool AddCourse(Course course)
    {
        if (Courses.Contains(course))
        {
            return false;
        }
        Courses.Add(course);
        return true;
    }

    public bool AddInstructor(Instructor instructor)
    {
        if (Instructors.Contains(instructor))
        {
            return false;
        }
        Instructors.Add(instructor);
        return true;
    }

    public Student FindStudent(int? studentId,string? name)
    {
        
        foreach (var student in Students)
        {
            if (student.Name == name)
            {
                return student;
            }
            if (student.StudentID == studentId)
            {
                return student;
            }
        }
        return null;
    }

    public string DisplayStudent()
    {
        string result = "";
        foreach (var student in Students)
        {
            result += student.PrintDetails()+ "\n";
        }
        return result;
    }

    public Course FindCourse(int? courseId,string? name)
    {
        foreach (var course in Courses)
        {
            if (course.Title == name)
            {
                return course;
            }
            if (course.CourseId == courseId)
            {
                return course;
            }
        }
        return null;
    }

    public string DisplayCourse()
    {
        string result = "";
        foreach (var course in Courses)
        {
            result += course.PrintDetails()+ "\n";
        }
        return result;
    }

    public Instructor FindInstructor(int instructorId)
    {
        foreach (var instructor in Instructors)
        {
            if (instructor.InstructorId == instructorId)
            {
                return instructor;
            }
        }
        return null;
    }

    public string DisplayInstructor()
    {
        string result = "";
        foreach (var instructor in Instructors)
        {
            result += instructor.PrintDetails()+"\n";
        }
        return result;
    }

    public bool ISEnrollStudentInCourse(int studentId, int courseId)
    {
        foreach (var student in Students)
        {
            if (student.StudentID == studentId)
            {
                foreach (var course in student.Courses)
                {
                    if (course.CourseId == courseId)
                    {
                        return true;
                    }
                }
                return false;
            }
        }
        return false;
    }

    public bool EnrollStudent(int studentId, int courseId)
    {
        foreach (var student in Students)
        {
            if (student.StudentID == studentId)
            {
                foreach (var course in Courses)
                {
                    if (course.CourseId == courseId)
                    {
                        student.Enroll(course);
                        return true;
                    }
                }
                return false;
            }
        }
        return false;
    }

    public string InsByCourse(int courseId)
    {
        string result = "";
        foreach (var course in Courses)
        {
            if (course.CourseId == courseId)
            {
                 result+=course.Instructor.PrintDetails();
            }
        }
        return result;
    }
    
  

    
}