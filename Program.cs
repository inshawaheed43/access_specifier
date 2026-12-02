//AJ KA TOPIC ACCESS SPECIFIERS HEIN - 2 DEC 26
//WE'VE 4 MAIN ACCESS MODIFIERS
// 1.PUBLIC
// 2. PRIVATE
// 3. PROTECTED
// 4. INTERNAL 
// _______________________________________________________________


// IN C# THE DEFAULT ACCESS MODIFIER FOR TOP-LEVEL CLASS AND STRUCT 
// IS INTERNAL, WHILE FOR METHODS, FIELDS OR PROPERTISE IS PRIVATE


// _______________________________________________________________


// OK PUBLIC: IT'S ACCESSIBLE IN ALL FIELDS LIKE WITHITH A CLASS, WITHIN 
// AN APPLICATION, WITHIN DERIVED CLASSES, OUTSIDE NAMESPACE BOUNDARY AND OUTSIDE NAMESPACE BOUNDARY'S DERIVED CLASSS 
// _______________________________________________________________

// PRIVATE: IS ONLY ACCESIBLE TO CURRENT CLASS
// WHILE PROTECTED IS ONLY ACCESSIBLE TO CURRENT, DERIVED AND OUTSIDE NAMESPACE
// BOUNDARY'S DERIVED CLASSES 

// ________________________________________________________________
// INTERNAL IS ONLY ACCESSIBLE FOR APPLICATION, 
// CURRENT CLASS, BOUDARY'S DERIVED CLASS, DERIVED OR CURRENT CLASS

// _______________________________________________________________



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
    static void Main()
    {
        // Employyees Mahad = new Employyees();
        // Mahad.ShowEmployeeDetails();

    }
}


