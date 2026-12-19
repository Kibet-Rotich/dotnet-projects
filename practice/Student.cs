
class Student
{
    public string Name{get; private set;} = "";
    public int Age{get; private set;}

    public Student(string name, int age)
    {
        if (String.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Student name cannot be empty");
        }

        if (age < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(age));
        }


        Name = name;
        Age = age;
    }

}