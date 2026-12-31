//Student class with int StudentId, string Name,  Dictionary<string, double> Grades attributes and a CalculateAverageGrade() method
public class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public Dictionary<string, double> Grades { get; set; }

    public Student(int studentId, string name)
    {
        StudentId = studentId;
        Name = name;
        Grades = new Dictionary<string, double>();
    }

    public double CalculateAverageGrade()
    {
        if (Grades.Count == 0)
            return 0;

        double total = 0;
        foreach (var grade in Grades.Values)
        {
            total += grade;
        }
        return total / Grades.Count;
    }
}