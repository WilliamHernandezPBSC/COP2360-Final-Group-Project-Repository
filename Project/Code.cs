using System;

using System.Collections.Generic;

using System.Linq;

 

class Contractor // Our group had many drafts to both of the classes, Tahj Denis had the best one, so we based off his draft.

{

    private string contractorName;

    private int contractorNumber;

    private DateTime startDate; // This has been changed into a string so that the class could be created by the user. The DateTime is incompatible with the user creation of a class.

 

    public Contractor(string name, int number, DateTime date)

    {

        contractorName = name;

        contractorNumber = number;

        startDate = date;

    }

 

    public string ContractorName

    {

        get { return contractorName; }

        set { contractorName = value; }

    }

 

    public int ContractorNumber

    {

        get { return contractorNumber; }

        set { contractorNumber = value; }

    }

 

    public DateTime StartDate

    {

        get { return startDate; }

        set { startDate = value; }

    }

}
class Subcontractor : Contractor // Derivative of the Contractor Class. 

{

    private int shift;

    private double hourlyPayRate;


    public Subcontractor(string name, int number, DateTime date,

                         int shift, double hourlyPayRate)

        : base(name, number, date)

    {

        this.shift = shift;

        this.hourlyPayRate = hourlyPayRate;

    }

    public int Shift

    {

        get { return shift; }

        set { shift = value; }

    }

 

    public double HourlyPayRate

    {

        get { return hourlyPayRate; }

        set { hourlyPayRate = value; }

    }

    public float CalculatePay(double hoursWorked) // This calculates the pay for the number of hours worked.

    {

        double totalPay = hourlyPayRate * hoursWorked;

        if (shift == 2)

        {

            totalPay = totalPay * 1.03;

        }

 

        return (float)totalPay;

    }

    public override string ToString()
    {
        return ContractorName;
    }

}

 

class Program
    {
        static void Main(string[] args)
        {
            

            bool escape = false; // User controled escape of the loop.
        
            List<Subcontractor> viewList = new List<Subcontractor>();

        

            while (escape == false)
            {


             Console.WriteLine("");
             Console.WriteLine("Please type in these options:");
             Console.WriteLine("Add, View and Calculate, Quit");
            
             string? caseString = Console.ReadLine()?.ToLower();
             string? inputString;
             string? inputString2;
             int inputNumber;
             int inputNumber2;
             double inputDouble;


             switch(caseString)
             {
                 case "add": // Simply adds the Subcontractor.
                
                  Console.WriteLine("What should the name of the Subcontractor be?");
                  inputString = Console.ReadLine();
                  Console.WriteLine("What should the number of the Subcontractor be?");
                  inputNumber = Convert.ToInt32(Console.ReadLine());
                  Console.WriteLine("What should the start date of the Subcontractor be? (Example 1/1/26)");
                  inputString2 = Console.ReadLine();
                  Console.WriteLine("What should the shift of the Subcontractor be? // 1: Day // 2: Night ");
                  inputNumber2 = Convert.ToInt32(Console.ReadLine());
                  Console.WriteLine("What should the Pay Rate of the Subcontractor be?");
                  inputDouble = Convert.ToDouble(Console.ReadLine());

                  
               
                  Subcontractor subContractors = new Subcontractor(inputString ?? "NULL", inputNumber, System.DateTime.Parse(inputString2 ?? "1/1/1969"), inputNumber2, inputDouble); // I added Null fallbacks to prevent warnings.

                   

                  viewList.Add(subContractors);

                  Console.WriteLine("You have created Subcontractor " + subContractors.ContractorName + ", with a number of " + subContractors.ContractorNumber + ", a start date of " + subContractors.StartDate + ", a shift of " + subContractors.Shift + ", and a pay rate of " + subContractors.HourlyPayRate + ".");
                  
                  break;
                
                 case "view and calculate": // This is the hardest part of the program to code, we only managed to figure it out by using linq.
                     Console.WriteLine("What is the Subcontractor you are trying to view and Calculate");

                     Console.WriteLine("");


                     foreach(Subcontractor classValue in viewList)
                     {
                         Console.WriteLine(classValue);
    
                     }

                     inputString = Console.ReadLine();

                    

                     Subcontractor selectedContractor = viewList.FirstOrDefault(contract => contract.ContractorName == inputString)!; // The ! mark is there to prevent a warning. This is to display the Contractor Selected.


                     Console.WriteLine("What is the hours that the contractor worked for?");

                     inputNumber = Convert.ToInt32(Console.ReadLine());

                     Console.WriteLine("");

                     Console.WriteLine("Name: " + selectedContractor?.ContractorName + ".");
                     Console.WriteLine("Number: " + selectedContractor?.ContractorNumber + ".");
                     Console.WriteLine("Start Date: " + selectedContractor?.StartDate + ".");
                     Console.WriteLine("Shift: " + selectedContractor?.Shift + ".");
                     Console.WriteLine("Hourly Pay Rate: " + selectedContractor?.HourlyPayRate + ".");
                     Console.WriteLine("Total Pay: " + selectedContractor?.CalculatePay(inputNumber) + ".");
                         
                     break;
                
                 case "quit": // This is pretty similar from the other group project.
                     escape = true; 
                     Console.WriteLine("Goodbye.");
                     break;
                 

            }
        }
        }
    }
