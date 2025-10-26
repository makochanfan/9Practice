using System;
namespace app1
{
    public class Person
    {
    private string name; 
    private int age;     
                         
    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    public int Age
    {
        get { return age; }
        set
        {
            if (value >= 0 && value <= 120)
            {
                age = value;
            }
            else
            {
                Console.WriteLine("Возраст должен быть от 0 до 120!");
                age = 0;
            }
        }
    }

    public Person(string name, int age)
    {
        Name = name;
        Age = age; 
    }
   
    public void SayHello()
    {
        Console.WriteLine($"Привет, я {Name}, мне {Age} лет!");
    }
    
    public static void Main(string[] args)
    {
        
        Person person1 = new Person("Даша", 17);
        person1.SayHello();  
                             
        Person person2 = new Person("Даша", 222);
        person2.SayHello();  

    }
}
}
