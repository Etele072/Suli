namespace _240919
{
    public class Human
    {
        public string Name;
        public int Birthyear;
    }
    public class Student:Human
    {
        public string Id;
        public string Class;

        public Student(string name, ushort birthyear, string classs, string id)
        {
            this.Name = name;
            this.Birthyear = birthyear;
            this.Class = classs;
            this.Id = id;
        }

        public override string ToString()
        {
            return $"Student name: {this.Name} class: {this.Class} year of birth: {this.Birthyear} ID: {this.Id}";
        }



    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Student me = new Student("Tedás Etele Marcell",2007,"12D","Csokis");

            Console.WriteLine(me);


            Console.ReadKey();
        }
    }
}
