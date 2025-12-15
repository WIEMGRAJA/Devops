using System;

namespace TimesheetApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Timesheet Application");
            
            // Exemple de code avec différentes qualités
            int result = CalculateHours(40, 5);
            Console.WriteLine($"Total hours: {result}");
            
            // Appel d'une méthode non utilisée (détectée par SonarQube)
            UnusedMethod();
        }
        
        static int CalculateHours(int regularHours, int overtimeHours)
        {
            // Duplicate code example
            int total = regularHours + overtimeHours;
            int total2 = regularHours + overtimeHours;
            
            return total;
        }
        
        static void UnusedMethod()
        {
            Console.WriteLine("This method is never called");
        }
    }
}
