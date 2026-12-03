using System;

using System.Collections.Generic;

 

class Contractor

{

    private string contractorName;

    private int contractorNumber;

    private DateTime startDate;

 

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
class Subcontractor : Contractor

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

    public float CalculatePay(double hoursWorked)

    {

        double totalPay = hourlyPayRate * hoursWorked;

        if (shift == 2)

        {

            totalPay = totalPay * 1.03;

        }

 

        return (float)totalPay;

    }

}

 

class Program
    {
        static void Main(string[] args)
        {
             
        }
    }
