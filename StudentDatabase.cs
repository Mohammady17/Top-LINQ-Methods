namespace csharptest;

public class StudentDatabase
{
    // This method simulates fetching student data from a database and returns an IQueryable<Student> collection.
    public static IQueryable<Student> GetStudentFromDb()
    {
        return new[] {
            new Student() {StudentID = 1, StudentName = "John Nigel", Score = 83, City = "NYC", IsActive = true} ,
            new Student() {StudentID = 2, StudentName = "Alex Roma", Score = 81, City = "CA", IsActive = true} ,
            new Student() {StudentID = 3, StudentName = "Boha Shamil", Score = 88, City = "CA", IsActive = false} ,
            new Student() {StudentID = 4, StudentName = "James Palatte", Score = 45, City = "NYC", IsActive = true} ,
            new Student() {StudentID = 5, StudentName = "Bon Jenova", Score = 85, City = "NYC", IsActive = false}
        }.AsQueryable();
    }
}
