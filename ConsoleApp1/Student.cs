public class Student
{

    private int id;
    private string name;
    private int age;

    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }

    public Student() { }
    public Student(int id, string name, int age)
    {
        this.id = id;
        this.name = name;
        this.age = age;
    }
}