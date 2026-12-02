// ABSTRACTION 
// IT'S A PRINCIPLE OF OOP C# THAT'S USED TO DISPLAY ONLY NECESSARY AND ESSTENTIAL 
// FEATURES OF AN OBJECT TO OUTSIDE WORLD

// MTLB APNE AP KO UTNA HI DIKHAO JITNE BNTA HAI 


class Employyees
{
    public int? EmpId;
    public string? EmpName;
    public double GrossPay;
    double TaxDeduction = 0.1;
    double netSalary;
    public Employyees(int Eid, string Ename, double Egrosspay)
    {
        this.EmpId = Eid;
        this.EmpName = Ename;
        this.GrossPay = Egrosspay;

    }


    void CalculateSalary()

    {
        if (GrossPay >= 30000)
        {
            netSalary = GrossPay - (TaxDeduction * GrossPay);
            System.Console.WriteLine("Your salary is: {0}", netSalary);
        }
        else
        {
            System.Console.WriteLine("Your salary is: {0}", GrossPay);
        }
    }

public void ShowEmployeeDetails()
    {
        this.CalculateSalary();
    }


}

class Program
{
     void Main()
    {
        // Employyees Mahad = new Employyees();
        // Mahad.ShowEmployeeDetails();

    }
}


// NOW IT'S ABSTRACT CLASSES AND METHODS
//  "ABSTRACT" KEYWORD IS USED FOR ABSTRACT CLASSED AND METHODS BELOW IS THE EXAMPLE


    // AN ABSTRACT CLASS CANNOT BE USED TO CREATE OBJECTS
    // AN ABSTRACT CLASS CAN HAVE BOTH ABSTRACT AND REGULAR METHODS


// THIS BELOW LINE IS ABSTRACT METHOD AND THEY DOESN'T HAVE ANY BODY
   
    // /WE CAN'T HAVE OBJECT IN ABSTRACT BUT IT'S CAN HAVE METHDOS 
    

abstract class Person
{
    public abstract void Show();
}
class Student
{
    
}
class Teacher
{
    
}

class Program1
{

    static void Main()
    {
        
    }
    
}


