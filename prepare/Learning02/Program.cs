using System;
using System.ComponentModel.DataAnnotations;

class Program
{
    
   }public class Job
{
    public string _jobTitle;
    public string _company;
    public int _startYear;
    public int _endYear;
    public void Display()
    {
        Console.WriteLine ($"{_jobTitle}{_company}{_startYear}{_endYear}");
    } 
    public class Resume
    {
        public string _name;
        public List <Job>_jobs = new List<Job>();

        
        public void Display(){
        foreach (var job in _jobs)
        {
            job.Display();
        }
    }}
    static void Main(string[] args)
    {
       Job job1 = new Job();
       job1._jobTitle = "Custodian";
       job1._company = "BYUI";
       job1._startYear = 2022;
       job1._endYear = 2022;

       Job job2 = new Job();
       job2._jobTitle = "Pharmacy Technician";
       job2._company = "Walgreens";
       job2._startYear = 2025;
       job2._endYear = 2026;

       Resume myResume = new Resume();
       myResume._name = "Carson Aller";
       
       
       myResume._jobs.Add(job1);
       myResume._jobs.Add(job2);

       myResume.Display();

    }


}