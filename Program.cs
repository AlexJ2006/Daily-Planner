// See https://aka.ms/new-console-template for more information//
// Console.WriteLine("Hello, World!");

using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Transactions;
internal class Program
{
    private static void Main(string[] args)
    {
        //initialising the lists
        //initial list of daily tasks
        List<string> list = new List<string>();
        list.Add("Get Out of Bed");
        list.Add("Clean Teeth");
        list.Add("Wash Face");
        list.Add("Make Breakfast");
        list.Add("Leave The House");

        //initial list of functions
        List<string> function = new List<string>();
        function.Add("Edit List");
        function.Add("View Current List");
        function.Add("Daily task help");


        //initialising the various functions needed
        //function that allows a break line to be inserted neatly into the code
        void insertBreak()
        {
            Console.WriteLine("");
        }
        //function that prints the items found within the FUNCTION list
        void functionPrint()
        {
            foreach (string item in function)
            {
                Console.WriteLine(item);
            }
        }
        //printList function prints the current list of daily tasks that the user has 
        void printList()
        {
            foreach (string item in list)
            {
                Console.WriteLine(item);
            }
        }
        //anythingElse function allows the user to say whether they wish to continue with another action in the program.
        void anythingElse()
        {
            Console.Write("Is there anything else you would like to do?");
            string anythingElseDecision = Console.ReadLine()!;

            if (anythingElseDecision == "Yes" || anythingElseDecision == "yes")
            {
                Console.Write("Would you like to view the avilable functions again?");
                string viewFunctionsAgain = Console.ReadLine()!;

                if (viewFunctionsAgain == "Yes" || viewFunctionsAgain == "yes")
                {
                    functionPrint();
                }
                else
                {
                    Console.WriteLine("Thank You. Program Terminated.");
                }
            }
        }
        //addItem function allows the user to add an item if they wish
        void addItem()
        {
            Console.Write("Would you like to add an item to your list?");
            //Reading their input decision.
            string itemAdd = Console.ReadLine()!;
            //If they wish to add an item...
            if (itemAdd == "Yes" || itemAdd == "yes")
            {
                Console.Write("Please enter the item you wish to ADD: ");
                string item = Console.ReadLine()!;
                list.Add(item);
                Console.WriteLine("ITEM ADDED");
            }
            viewList();
        }
        //Setting the viewList function that will allow the user to view the current list
        void viewList()
        {
            Console.Write("Would you like to view the list?");
            string viewDecision = Console.ReadLine()!;

            if (viewDecision == "Yes" || viewDecision == "yes")
            {
                printList();
            }
            else
            {
                anythingElse();

            }
        }

        //removeItem function allows the user to remove an item
        void removeItem()
        {
            Console.Write("Would you like to remove an item from the list?");
            string itemRemove = Console.ReadLine()!;

            if (itemRemove == "Yes" || itemRemove == "yes")
            {
                Console.WriteLine("Please enter the item you wish to REMOVE");
                Console.WriteLine("OR");
                Console.Write("enter V to view the list again");
                string viewTheList = Console.ReadLine()!;

                if (viewTheList == "V" || viewTheList == "v")
                {
                    viewList();
                }
            }
            else
            {
                anythingElse();
            }
        }


        // Function Printer
        insertBreak();
        Console.WriteLine("Welcome to DAILY PLANNER");
        insertBreak();
        //Presents the functions to the user.
        functionPrint();
        insertBreak();
        Console.Write("Which of the functions ABOVE would you like to perform? ");
        string initialDecision = Console.ReadLine();
        //Using the break function to separate the lines. 

        //If the initial decision made by the user is equal to any of the following variations of "EDIT LIST"...
        if (initialDecision == "Edit List" || initialDecision == "edit list" || initialDecision == "edit")
        {
            addItem();
        }
        //else, if they  wish to view the list...
        else if (initialDecision == "View Current List" || initialDecision == "view current list" || initialDecision == "view list")
        {
            viewList();
        }
        //else, if they wish to continue onto the daily planner...
        else if (initialDecision == "Daily task help" || initialDecision == "daily task help" || initialDecision == "daily planner")
        {
            // need to add the daily planner function into here
        }
    }
}

