namespace task2;

public class Instructor
{
    public int InstructorId;
    private string Name;
    private string Specialization;

    public Instructor(int instructorId, string name, string specialization)
    {
        InstructorId = instructorId;
        Name = name;
        Specialization = specialization;
    }

    public string PrintDetails()
    {
        return $"Instructor {InstructorId}: {Name}: {Specialization}";
    }
}