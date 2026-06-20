public class Student
{

    private string _name;
    private int _age;

    public Student(string name, int age)
    {
        _name = name;
        _age = age;
    }


    public void DisplayInfo()
    {
        Console.WriteLine($"Name: {_name}, Age: {_age}");
    }

    public string GetName()
    {
        return _name;
    }
}