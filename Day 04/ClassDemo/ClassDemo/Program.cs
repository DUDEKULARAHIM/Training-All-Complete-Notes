using ClassDemo;

Person person;
person = new Person();
person.AcceptDetails();
person.DisplayDetails();
//System.Console.WriteLine(person.Password);    // Error
Person person2 = new Person();  // Default constructor is called
person2.DisplayDetails();
Person person3 = new Person("Usha", "2002/10/05", "secret@123");    // Parameterised constructor is called
person.DisplayDetails();

Employee emp = new Employee();
emp.AcceptDetails();
emp.DisplayDetails();
Employee emp2 = new Employee("Devi", "1992/10/04", "hello@123", 101, 34000);
emp2.DisplayDetails();
