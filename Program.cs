using csharptest;

namespace MyApp;
class Program
{
    public static void Main()
    {
        // Fetch the student data from the database
        var studentList = StudentDatabase.GetStudentFromDb();

        // Active, score more than 80, NYC
        var condition1 = studentList.Where(x => x.IsActive == true &&
                                                x.Score > 80 &&
                                                x.City == "NYC");

        // Active, score more than 80 or city is CA
        var condition2 = studentList.Where(x => x.IsActive == true &&
                                                (x.Score > 80 || x.City == "CA"))
                                    .Select(x => x.StudentName);

        // Name starts with B and make projection to Minimal class
        var condition3 = studentList.Where(x => x.StudentName.ToUpper().StartsWith('B'))
                                    .Select(x => new MinimalStudent()
                                    {
                                        StudentName = x.StudentName,
                                        Score = x.Score
                                    });


        // Non active, sorted by decending by score
        var condition4 = studentList.Where(x => x.IsActive == false)
                                    .OrderByDescending(x => x.Score);

        // Average of scores
        var condition5 = studentList.Average(x => x.Score);

        // Average of CA, active students who have letter r or d in their names
        var condition6 = studentList.Where(x => x.IsActive == true &&
                                                x.City == "CA" &&
                                                (x.StudentName.ToUpper().Contains("R") ||
                                                x.StudentName.ToUpper().Contains("D")))
                                    .Average(x => x.Score);

        foreach (var item in condition3)
        {
            Console.WriteLine(item.StudentName);
        }
    }
}

