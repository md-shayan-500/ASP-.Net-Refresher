//Display menue method to provide options in cocsole to select from below and read input:
bool isRunning = true;
void DisplayMenu()
{
    Console.WriteLine("=================================");
    Console.WriteLine("   STUDENT GRADE MANAGEMENT");
    Console.WriteLine("=================================");
    Console.WriteLine();
    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. Assign Grades");
    Console.WriteLine("3. Calculate Average Grade");
    Console.WriteLine("4. Display All Students");
    Console.WriteLine("5. Display Student by Id");
    Console.WriteLine("6. Exit");
    Console.WriteLine("Enter your choice: ");

    //read input from console and return it as int
    int choice = Convert.ToInt32(Console.ReadLine());

    //switch statement to handle the choice
    switch (choice)
    {
        case 1:
            AddStudent();
            break;
        case 2:
            AssignGrades();
            break;
        case 3:
            CalculateAverageGrade();
            break;
        case 4:
            DisplayAllStudents();
            break;
        case 5:
            DisplayStudentById();
            break;
        case 6:
            isRunning = false;
            Console.WriteLine("Exiting the program. Goodbye!");
            break;
        default:
            Console.WriteLine("Invalid choice. Please try again.");
            break;
    }
}

//Global Dictionary to store students with StudentId as key and Student object as value
Dictionary<int, Student> students = new Dictionary<int, Student>();

//Method to add student to the students dictionary
void AddStudent()
{
    Console.WriteLine("Enter Student Id: ");
    //read input from console and try to convert it otherwise display error to enter id as number
    int studentId;
    while (!int.TryParse(Console.ReadLine(), out studentId))
    {
        Console.WriteLine("Invalid input. Please enter a valid Student Id (number): ");
    }
    //Check if studentId already exists in the dictionary
    if (students.ContainsKey(studentId))
    {
        Console.WriteLine("Student with this Id already exists.");
        return;
    }
    Console.WriteLine("Enter Student Name: ");
    string name = Console.ReadLine();

    Console.WriteLine("Enter subjects and grades (format: subject:grade), type 'done' when finished:");
    var grades = new Dictionary<string, double>(); //to store entered grades
    //read grade input from console until user types 'done'
    IEnumerable<string>  input = ReadGrades();
    //parse the input and add to grades dictionary
    foreach (var item in input)
    {
        var parts = item.Split(':');
        if (parts.Length != 2)
        {
            Console.WriteLine("Invalid format. Please enter in the format: subject:grade");
            continue;
        }
        string subject = parts[0].Trim();
        double grade;
        if (!double.TryParse(parts[1].Trim(), out grade))
        {
            Console.WriteLine("Invalid grade. Please enter a valid number.");
            continue;
        }
        grades.Add(subject, grade);
    }
    

    Student student = new Student(studentId, name);
    //add the grades to the student object
    foreach (var grade in grades)
    {
        student.Grades.Add(grade.Key, grade.Value);
    }
    students.Add(studentId, student);
    Console.WriteLine("Student added successfully.");
}

//method to read grades from console until user types 'done'
IEnumerable<string> ReadGrades()
{
    while (true)
    {
        string input = Console.ReadLine();
        if (input.ToLower() == "done")
            break;
        yield return input;
    }
}

//Method to assign new grades to an existing student or update existing grades
void AssignGrades()
{
    Console.WriteLine("Enter Student Id to assign grades: ");
    int studentId;
    while (!int.TryParse(Console.ReadLine(), out studentId))
    {
        Console.WriteLine("Invalid input. Please enter a valid Student Id (number): ");
    }
    //Check if studentId exists in the dictionary
    if (!students.ContainsKey(studentId))
    {
        Console.WriteLine("Student with this Id does not exist.");
        return;
    }
    Student student = students[studentId];
    Console.WriteLine($"Assigning grades for {student.Name}. Enter subjects and grades (format: subject:grade), type 'done' when finished:");

    //read grade input from console until user types 'done'
    IEnumerable<string> input = ReadGrades();
    //parse the input and add to student's grades dictionary
    foreach (var item in input)
    {
        var parts = item.Split(':');
        if (parts.Length != 2)
        {
            Console.WriteLine("Invalid format. Please enter in the format: subject:grade");
            continue;
        }
        string subject = parts[0].Trim();
        double grade;
        if (!double.TryParse(parts[1].Trim(), out grade))
        {
            Console.WriteLine("Invalid grade. Please enter a valid number.");
            continue;
        }
        //update or add the grade for the subject
        student.Grades[subject] = grade;
    }
    Console.WriteLine("Grades assigned successfully.");
}

//method to read student id and calculate average grade using CalculateAverageGrade() method of Student class
void CalculateAverageGrade()
{
    Console.WriteLine("Enter Student Id to calculate average grade: ");
    int studentId;
    while (!int.TryParse(Console.ReadLine(), out studentId))
    {
        Console.WriteLine("Invalid input. Please enter a valid Student Id (number): ");
    }
    //Check if studentId exists in the dictionary
    if (!students.ContainsKey(studentId))
    {
        Console.WriteLine("Student with this Id does not exist.");
        return;
    }
    Student student = students[studentId];
    double averageGrade = student.CalculateAverageGrade();
    Console.WriteLine($"Average grade for {student.Name} is: {averageGrade}");
}

//Method to display all students in the students dictionary with their name, Id, subjects and respective grades and average grade in tabular format like below example:
void DisplayAllStudents()
{
    Console.WriteLine("=================================");
    Console.WriteLine("         STUDENT RECORDS");
    Console.WriteLine("=================================");
    Console.WriteLine();
    foreach (var student in students.Values)
    {
        Console.WriteLine($"Student ID: {student.StudentId}");
        Console.WriteLine($"Student Name: {student.Name}");
        Console.WriteLine();
        Console.WriteLine("Subject          Grade");
        foreach (var grade in student.Grades)
        {
            Console.WriteLine($"{grade.Key,-15} {grade.Value}");
        }
        double averageGrade = student.CalculateAverageGrade();
        Console.WriteLine();
        Console.WriteLine($"Average Grade: {averageGrade:F2}");
        Console.WriteLine();
        Console.WriteLine("---------------------------------");
        Console.WriteLine();
    }
}

//Display individual student record using Id and display name, subjects and respective grades and average grade in tabular format like below example:
void DisplayStudentById()
{
    Console.WriteLine("Enter Student Id to display record: ");
    int studentId;
    while (!int.TryParse(Console.ReadLine(), out studentId))
    {
        Console.WriteLine("Invalid input. Please enter a valid Student Id (number): ");
    }
    //Check if studentId exists in the dictionary
    if (!students.ContainsKey(studentId))
    {
        Console.WriteLine("Student with this Id does not exist.");
        return;
    }
    Student student = students[studentId];
    Console.WriteLine($"Student ID: {student.StudentId}");
    Console.WriteLine($"Student Name: {student.Name}");
    Console.WriteLine();
    Console.WriteLine("Subject          Grade");
    foreach (var grade in student.Grades)
    {
        Console.WriteLine($"{grade.Key,-15} {grade.Value}");
    }
    double averageGrade = student.CalculateAverageGrade();
    Console.WriteLine();
    Console.WriteLine($"Average Grade: {averageGrade:F2}");
}

//Trigger the DisplayMenu method in a loop until user selects exit option
while (isRunning)
{
    DisplayMenu();
}
