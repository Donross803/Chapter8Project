using System;

namespace AttendanceTracker
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Classroom Attendance Tracker!");

            int numStudents;
            while (true)
            {
                Console.Write("Enter the number of students: ");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out numStudents) && numStudents > 0)
                    break;
                Console.WriteLine("Please enter a valid positive integer.");
            }

            string[] studentNames = new string[numStudents];

            for (int i = 0; i < numStudents; i++)
            {
                while (true)
                {
                    Console.Write($"Enter name for student #{i + 1}: ");
                    string? name = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        studentNames[i] = name.Trim();
                        break;
                    }
                    Console.WriteLine("Name cannot be empty. Please enter a valid name.");
                }
            }

            int[,] attendance = new int[numStudents, 5];

            for (int i = 0; i < numStudents; i++)
            {
                Console.WriteLine($"\nAttendance for {studentNames[i]} (Y/N):");
                for (int day = 0; day < 5; day++)
                {
                    while (true)
                    {
                        Console.Write($"  Day {day + 1}: ");
                        string? resp = Console.ReadLine();
                        if (resp == null)
                        {
                            Console.WriteLine("Please enter Y or N.");
                            continue;
                        }
                        string norm = resp.Trim().ToUpperInvariant();
                        if (norm == "Y")
                        {
                            attendance[i, day] = 1;
                            break;
                        }
                        else if (norm == "N")
                        {
                            attendance[i, day] = 0;
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid input. Enter Y for present or N for absent.");
                        }
                    }
                }
            }

            Console.WriteLine("\n--- Attendance Summary ---");

            int[] totals = new int[numStudents];

            for (int i = 0; i < numStudents; i++)
            {
                int totalDays = 0;
                for (int day = 0; day < 5; day++)
                {
                    totalDays += attendance[i, day];
                }
                totals[i] = totalDays;
                double average = totalDays / 5.0; // fraction of days attended

                Console.WriteLine($"{studentNames[i]} attended {totalDays}/5 days (Average: {average * 100:F1}%)");
                if (totalDays == 5)
                    Console.WriteLine(" -> Perfect Attendance!");
                else if (totalDays == 0)
                    Console.WriteLine(" -> Needs Improvement!");

                // Optional visual chart: show '*' per day attended
                Console.Write("   Attendance chart: ");
                for (int s = 0; s < totalDays; s++)
                    Console.Write('*');
                Console.WriteLine();
            }

            // Find students with perfect attendance and lowest attendance
            int min = int.MaxValue;
            for (int i = 0; i < numStudents; i++)
                if (totals[i] < min) min = totals[i];

            Console.WriteLine();
            Console.WriteLine("Students with perfect attendance:");
            bool anyPerfect = false;
            for (int i = 0; i < numStudents; i++)
            {
                if (totals[i] == 5)
                {
                    Console.WriteLine($" - {studentNames[i]}");
                    anyPerfect = true;
                }
            }
            if (!anyPerfect)
                Console.WriteLine(" None");

            Console.WriteLine("\nStudent(s) with lowest attendance:");
            for (int i = 0; i < numStudents; i++)
            {
                if (totals[i] == min)
                    Console.WriteLine($" - {studentNames[i]} ({totals[i]}/5)");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
