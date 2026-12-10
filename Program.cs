using System;

namespace HelloWorld
{
  class Program
  {
    static void Main(string[] args)
    {
      Console.WriteLine("Hello World!");
      // peanemis
      Console.WriteLine("I am Learning C#"); //also peanemis
      const string pean = "peanemis";
      Console.WriteLine(pean);
      /* multiline
      peanemis */
      Console.WriteLine(3 + 3);
      int a;
      a = 3 + 4; // should total to 6 \n 7 hehe
      Console.WriteLine(a);
      Console.Write("Hello World! ");
      Console.Write("I will print on the same line.");
      Console.WriteLine("I will print on the next line.");
      Console.Write("However, I will print on the same line as the previous line.");
      string name = "John";
      Console.WriteLine("Hello " + name);
      int x, y, z;
      x = y = z = 50;
      Console.WriteLine(z);
      // Student data
      string studentName = "Bartholomew";
      int studentId = 15;
      int studentAge = 23;
      double studentFee = 75.25;
      char studentGrade = 'B';

      // Print variables
      Console.WriteLine("Student name: " + studentName);
      Console.WriteLine("Student ID: " + studentId);
      Console.WriteLine("Student age: " + studentAge);
      Console.WriteLine("Student fee: " + studentFee);
      Console.WriteLine("Student grade: " + studentGrade);
      var evilNum = 5; // auto selected variable type :3
      Console.WriteLine(evilNum);
      // "var score;" would be evil n shii because it would be unassigned and throw an error
      /* "var beans = 56;" would be fine unless
      "var beans = 5.6" because thats a float and not an int */
    }
  }
}