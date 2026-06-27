namespace csharptest;

public class Student
{
    // This class represents a student with properties such as StudentID, StudentName, Score, IsActive, and City.
    public int StudentID { get; set; }
    public required string StudentName { get; set; }
    public int Score { get; set; }
    public bool IsActive { get; set; }
    public required string City { get; set; }
}

public class MinimalStudent
{

    // This class represents a minimal view of a student with only the StudentName and Score properties.
    public string StudentName { get; set; }
    public int Score { get; set; }
}
