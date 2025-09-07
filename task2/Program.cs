namespace task2;

class Program
{
    static void Main(string[] args)
    {
        
        List<Student> students = new List<Student>();
        List<Instructor> instructors = new List<Instructor>();
        List<Course> courses = new List<Course>();
        var manger = new StudentManager(students,courses,instructors);
        while (true)
        {
            Console.WriteLine($"============================================\n" +
                              $"============================================\n" +
                              $"1. Add Student \n" +
                              $"2. Add Instructor\n" +
                              $"3. Add Course \n" +
                              $"4. Enroll Student in Course\n" +
                              $"5. Show All Students\n" +
                              $"6. Show All Courses\n" +
                              $"7. Show All Instructors\n" +
                              $"8. Find the student by id or name\n" +
                              $"9. Fine the course by id or name\n" +
                              $"10. Check if the student enrolled in specific course\n" +
                              $"11 Return the instructor name by course name" +
                              $"12. Exit\n" +
                              $"===============================================\n" +
                              $"===============================================\n");
            Console.Write("Select an option: ");
            int sel = Convert.ToInt32(Console.ReadLine());
            switch (sel)
            {
                case 1:
                    Console.Write("Enter Student ID: ");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter Student Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Enter Student Age: ");
                    int age = Convert.ToInt32(Console.ReadLine());
                    // Student std1 = new Student(id, name, age);
                    students.Add(new Student(id, name, age));
                    // manger.AddStudent(std1);
                    Console.WriteLine("Student Added Successfully");
                    break;
                case 2:
                    Console.Write("Enter Instructor ID: ");
                    int in_id = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter Instructor Name: ");
                    string in_name = Console.ReadLine();
                    Console.Write("Enter Instructor Specialization: ");
                    string in_spec = Console.ReadLine();
                    // Instructor ins1 = new Instructor(in_id, in_name, in_spec);
                    instructors.Add(new Instructor(in_id, in_name, in_spec));
                    // manger.AddInstructor(ins1);
                    Console.WriteLine("Instructor Added Successfully");
                    break;
                case 3:
                    Console.Write("Enter Course ID: ");
                    int c_id = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter Course Name: ");
                    string c_name = Console.ReadLine();
                    Console.WriteLine(manger.DisplayInstructor());
                    Console.Write("Enter Course InstructorID : ");
                    int c_in_id = Convert.ToInt32(Console.ReadLine());
                    var ins_c = manger.FindInstructor(c_in_id);
                    // Course c1 = new Course(c_id, c_name, ins_c);
                    courses.Add(new Course(c_id, c_name, ins_c));
                    // manger.AddCourse(c1);
                    Console.WriteLine("Course Added Successfully");
                    break;
                case 4:
                    Console.WriteLine(manger.DisplayCourse());
                    Console.Write("Enter Course ID: ");
                    int c_s_id = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine(manger.DisplayStudent());
                    Console.Write("Enter Student ID: ");
                    int s_c_id = Convert.ToInt32(Console.ReadLine());
                    
                    manger.EnrollStudent(s_c_id, c_s_id);
                    Console.WriteLine("Student Enrolled Successfully");
                    break;
                case 5:
                    Console.WriteLine("All The Students");
                    Console.WriteLine(manger.DisplayStudent());
                    break;
                case 6:
                    Console.WriteLine("All Courses");
                    Console.WriteLine(manger.DisplayCourse());
                    break;
                case 7:
                    Console.WriteLine("All Instructors");
                    Console.WriteLine(manger.DisplayInstructor());
                    break;
                case 8:
                    Console.Write("Search for student by id or name(1 for ID),(2 for Name): ");
                    int sel_s=Convert.ToInt32(Console.ReadLine());
                    if (sel_s==1)
                    {
                        Console.Write("Enter Student ID: ");
                        int id_s=Convert.ToInt32(Console.ReadLine());
                        var std = manger.FindStudent(id_s,null);
                        
                        Console.WriteLine(std.PrintDetails());
                        break;
                    }

                    if (sel_s==2)
                    {
                        Console.Write("Enter Student Name: ");
                        string std_name = Console.ReadLine();
                        var std = manger.FindStudent(null,std_name);
                        
                        Console.WriteLine(std.PrintDetails());
                        break;
                    }
                    break;
                case 9:
                    Console.Write("Search for Course by id or name(1 for ID),(2 for Name): ");
                    int sel_c=Convert.ToInt32(Console.ReadLine());
                    if (sel_c==1)
                    {
                        Console.Write("Enter Course ID: ");
                        int id_c=Convert.ToInt32(Console.ReadLine());
                        var crs = manger.FindCourse(id_c,null);
                        
                        Console.WriteLine(crs.PrintDetails());
                        break;
                    }

                    if (sel_c==2)
                    {
                        Console.Write("Enter Course Name: ");
                        string crs_name = Console.ReadLine();
                        var crs = manger.FindCourse(null,crs_name);
                        
                        Console.WriteLine(crs.PrintDetails());
                        break;
                    }
                    break;
                case 10:
                    Console.WriteLine(manger.DisplayCourse());
                    Console.Write("Enter Course ID: ");
                    int _c_s_id = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine(manger.DisplayStudent());
                    Console.Write("Enter Student ID: ");
                    int _s_c_id = Convert.ToInt32(Console.ReadLine());
                    bool cheak = manger.ISEnrollStudentInCourse(_s_c_id, _c_s_id);
                    if (cheak)
                    {
                        Console.WriteLine("Student Already Enrolled");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Student Not Enrolled");
                        break;
                    }
                    break;
                case 11:
                    Console.Write("Enter Course ID: ");
                    int c_i_id = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine(manger.InsByCourse(c_i_id));
                    break;
                
                case 12:
                    return;
                    
                    
            }
        }
    }
}