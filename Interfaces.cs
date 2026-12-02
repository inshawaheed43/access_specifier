// OK SO ANOTHER WAY TO ACHIEVE ABSTRACTION IS BY USING INTERFACES


// IT'S EXACT LIKE ABSTRACT CLASSES
// IT SATRTS WITH INTERFACE KEYWORD WITH SAME EMPTY METHODS WITH NO BODY
// BY DEFAULT THE MEMBERS OF INTERFACE ARE ALREADY ABSTRACT AND PUBLIC
// IT'S JUST NOT CONTANING ANY FIELDS OR VARS
// on line 14 you can un-comment it

interface Progam3
{
    void ImInsha();
    void Helloeeee();
    // int insha = 2;

}


// OK SO WE CAN ONLY ACCESSS AND RUN INTERFACE VIA ANOTHER CLASS PROGRAM 
// BOVE IS INTERFACE AND BELOW IS THE DERIVED CLASS STHAT'S INHERITING ABOVE 
// INTERFCAE AD AFTER THAT WE'RE GOING TO CALL VERY METHODS MADE IN INTERFACE AS "PUBLIC METHODS"
// IN DERVIED CLASS
class Noor : Progam3
{
    public void ImInsha()
    {
        System.Console.WriteLine("The Insha Says: DO IT NOW");
    }
    public void Helloeeee()
    {
        System.Console.WriteLine("HELOOOOOOOOOOOOOOOOO");
    }

}

class Pro
{
     void Main()
    {

        Noor no = new Noor();
        no.ImInsha();
        Noor no1 = new Noor();
        no1.Helloeeee();
    }
}


// _______________________________________________________________________-
// MULTIPLE-INTERFACES
// TO CREATE MULTIPLE INTERFACE WE CAN SEPRATE THEM VIA A SIMPLE COMMA


interface p1
{
    void p1Method();
}
interface p2
{
    void p2Method();

}

class p3 : p1, p2
{

    public void p1Method()
    {
System.Console.WriteLine("I'm from interface p1");

    }
     public void p2Method()
    {
System.Console.WriteLine("I'm from interface p2");


    }
}

class p4
{
    static void Main()
    {
        
        p3 no2 = new p3();
        no2.p1Method();
        no2.p2Method();
    }
}