using System;
//using System.Collections.Generic;
public class TODOAPP
{
    static List<string> tasks = new List<string>();
    
    public static void Main()

    {

    Start:
        //Console.Clear();
        Console.WriteLine("Welcome to  my TODO App");
        Console.WriteLine("What would you like to do?");
        Console.WriteLine("1 - Add Task");
        Console.WriteLine("2 - View Task");
        Console.WriteLine("3 - Delete Task");
        Console.WriteLine("4 - Exit");
        //int  choice = int.Parse(Console.ReadLine());


        bool isChoiceNumber = int.TryParse(Console.ReadLine(), out int choice);



        if (!isChoiceNumber)
        {
            Console.WriteLine("Invalid input. Please enter a number between 1 and 4.");
            goto Start;
        }

        else
        {
            switch (choice)
            {
                case 1:
                    AddTask();
                    break;

                case 2:
                    ViewTask();
                    break;

                case 3:
                    DeleteTask();
                    break;

                case 4:
                    ExitTask();
                    return;

                default:
                    Console.WriteLine("Invalid choice. Please enter a number between 1 and 4.");
                    goto Start;


            }

        continueChoice:
            Console.WriteLine("Would you like to perform another action? (yes/no)");
            string continueChoice = Console.ReadLine().ToUpper();

            switch (continueChoice)

            {

                case "YES": 
                    goto Start; 

                   
                case "NO":
                    break;


                default: Console.WriteLine("Invalid input. Please enter 'Yes' or 'No'.");
                    goto continueChoice;
            }


        }

    }


    public static void AddTask()
    {
        Console.WriteLine("Enter: ");
        string Task = Console.ReadLine();
        tasks.Add(Task);

        Console.WriteLine("Task added successfully!");
        Console.ReadKey();
    }

    public static void ViewTask()
    {
        if (tasks.Count == 0)
        { Console.WriteLine("No Task Added yet"); }

        else { for (int i = 0; i < tasks.Count; i++)
            {
                Console.WriteLine($"{i + 1} {tasks[i]}");
            }
        }

        //Pause();
    }


    public static void DeleteTask()
    { 
        ViewTask();

    IndexNumber:
        if (tasks.Count == 0)

        {
            Console.WriteLine("No tasks to delete");
            return;
        }


        Console.WriteLine(" Enter the Index of the Task you want to delete: ");

        bool isIndexNumber = int.TryParse(Console.ReadLine(), out int index);



      if (!isIndexNumber)
        {
            Console.WriteLine($"Invalid input.. Enter a valid number between 1 and  {tasks.Count}");

            goto IndexNumber;
        }

       if     (index > 0 && index <= tasks.Count)

            {
                tasks.RemoveAt(index - 1);
                Console.WriteLine("Task deleted successfully!");

                ViewTask();
                Console.ReadKey();
            }


        }

    
    public static void ExitTask()
    {

    }
}