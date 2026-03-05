namespace oop_assignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //part 01
            #region Q1
            //Q1 : Explain with code example how class and struct behave differently 


            // struct is value type and class is reference type. When we assign a struct to another struct,
            // a copy of the struct is created.
            // When we assign a class to another class, a reference to the same object is created.


            //        struct PointStruct
            //        {
            //    public int X;
            //}

            //class PointClass
            //{
            //    public int X;
            //}

            //class Program
            //{
            //    static void Main()
            //    {
            //        PointStruct s1 = new PointStruct();
            //        s1.X = 10;

            //        PointStruct s2 = s1;
            //        s2.X = 20;

            //        Console.WriteLine(s1.X); // 10


            //        PointClass c1 = new PointClass();
            //        c1.X = 10;

            //        PointClass c2 = c1;
            //        c2.X = 20;

            //        Console.WriteLine(c1.X); // 20
            //    }
            //}


            #endregion

            #region Q2
            //Explain the difference between public and private access modifiers with an example.
            // The public access modifier allows members of a class to be accessed from outside the class,
            // while the private access modifier restricts access to members of a class to within the class itself.


            //puplic

            //        class Person
            //        {
            //    public string Name;

            //    public void SayHello()
            //    {
            //        Console.WriteLine("Hello " + Name);
            //    }
            //}

            //class Program
            //{
            //    static void Main()
            //    {
            //        Person p = new Person();
            //        p.Name = "Ahmed";
            //        p.SayHello();
            //    }
            //}

            //private

            //        class Person
            //        {
            //    private int age;

            //    public void SetAge(int a)
            //    {
            //        age = a;
            //    }

            //    public void PrintAge()
            //    {
            //        Console.WriteLine(age);
            //    }
            //}

            //class Program
            //{
            //    static void Main()
            //    {
            //        Person p = new Person();

            //        // p.age = 20;  ==> Error

            //        p.SetAge(20);
            //        p.PrintAge();
            //    }
            //}



            #endregion

            #region Q3
            //Q3: Describe the steps to create and use a class library in Visual Studio.
            //open visual studio
            //create a new project
            //select class library
            //write your code in the class library
            //build the class library
            //add reference to the class library in your main project
            //use the classes and methods from the class library in your main project
            //build and run your main project

            #endregion

            #region Q4
            //Q4 : What is a class library? Why do we use class libraries?
            //  a class library is a collection of classes and methods that can be used by other applications.
            // We use class libraries to reuse code and to organize our code into logical units.
            // Class libraries can also be shared with other developers,
            // which can save time and effort when developing applications.
            // you are  not able to run this code because it is a class library it does not have a main method to run the application.

            //why ?
            // reusability: Class libraries allow developers to reuse code across multiple projects, which can save time and effort.
            // organization: Class libraries help to organize code into logical units, making it easier to maintain and understand.
            // sharing: Class libraries can be shared with other developers, which can help to promote collaboration and code sharing within a development team or community.
            // teamwork : different developers work on different libraries

            #endregion

            //part 02

            Console.Write("Enter Movie Name: ");
            string movie = Console.ReadLine();

            Console.Write("Enter Ticket Type (0 = Standard , 1 = VIP , 2 = IMAX ): ");
            string input = Console.ReadLine();

            TicketType type;

            if (int.TryParse(input, out int num))
            {
                type = (TicketType)num;
            }
            else
            {
                Enum.TryParse(input, true, out type);
            }

            Console.Write("Enter Seat Row (A, B, C...): ");
            char row = char.Parse(Console.ReadLine());

            Console.Write("Enter Seat Number: ");
            int number = int.Parse(Console.ReadLine());

            Console.Write("Enter Price: ");
            double price = double.Parse(Console.ReadLine());

            Console.Write("Enter Discount Amount: ");
            double discount = double.Parse(Console.ReadLine());

            Seat seat = new Seat(row, number);

            Ticket ticket = new Ticket(movie, type, seat, price);

            ticket.PrintTicket(14);

            Console.WriteLine("\n===== After Discount =====");

            Console.WriteLine($"Discount Before : {discount:F2}");

            ticket.ApplyDiscount(ref discount);

            Console.WriteLine($"Discount After  : {discount:F2}");

            ticket.PrintTicket(14);
        }
    }
}
