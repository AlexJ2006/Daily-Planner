// See https://aka.ms/new-console-template for more information//
// Console.WriteLine("Hello, World!");

using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Transactions;
//Creating the function that allows me to add a new, blank line to enhance the use3r experience.
void insertBreak()
{
    Console.WriteLine("");
}


//Setting the initial list of items.
List<string> list = new List<string>();
    list.Add("Get Out of Bed");
    list.Add("Clean Teeth");
    list.Add("Wash Face");
    list.Add("Make Breakfast");
    list.Add("Leave The House");

//Setting the function that allows me to print the list of the items to the user.
//This needs to come after the list otherwise the program doesn't recognise that there is a List present.
void printList()
{
    foreach (string item in list)
    {
        Console.WriteLine(item);
    }
}

//Asking the user whether they wish to add an item.
// while (true)
// {
//     Console.Write("Would you like to add an item to your list?");
//     //Reading their input decision.
//     string itemAdd = Console.ReadLine();
//     //If they wish to add an item...
//     if (itemAdd == "Yes" || itemAdd == "yes")
//     {
//         Console.Write("Please enter the item you wish to add: ");
//         string item = Console.ReadLine();
//         list.Add(item);
//         Console.WriteLine("ITEM ADDED");
//     }
//     //else, if they do not wish to add an item...
//     else
//     {
//         Console.Write("Would you like to view the list?");
//         string viewDecision = Console.ReadLine();

//         if (viewDecision == "Yes" || viewDecision == "yes")
//         {
//             printList();
//         }
//         else
//         {
//             Console.WriteLine("Thank you, Program Terminated");
//         }
//     }
// }

// Console.Write("What are you currently doing?");
// string currentTask = Console.ReadLine();

// if (currentTask == "Get Out Of Bed")
// {
//     Console.WriteLine("Next you should:");
//     Console.WriteLine(list[1]);
// }
// else if (currentTask == "Clean Teeth" || currentTask == "clean teeth")
// {
//     Console.WriteLine("Next you should:");
//     Console.WriteLine(list[2]);
// }
// else if (currentTask == "Wash Face" || currentTask == "wash face")
// {
//     Console.WriteLine("Next you should:");
//     Console.WriteLine(list[3]);
// }
// else if (currentTask == "Make Breakfast" || currentTask == "make breakfast")
// {
//     Console.WriteLine("Next you should:");
//     Console.WriteLine(list[4]);
// }
// else
// {
//     Console.WriteLine("You have nothing else to do!");
// }

List<string> function = new List<string>();
    function.Add("Edit List");
    function.Add("View Current List");
    function.Add("Daily task help");

void functionPrint()
{
    foreach (string item in function)
    {
        Console.WriteLine(item);
    }
}
// Function Printer
insertBreak();
Console.WriteLine("Welcome to DAILY PLANNER");
insertBreak();
//Presents the functions to the user.
functionPrint();
insertBreak();
Console.Write("Which of the functions ABOVE would you like to perform");
string initialDecision = Console.ReadLine();
//Using the break function to separate the lines. 


//If the initial decision made by the user is equal to any of the following variations of "EDIT LIST"...
if (initialDecision == "Edit List" || initialDecision == "edit list" || initialDecision == "edit")
{
    addItem();
}
    //else, if they do not wish to add an item...
else
{
    
}

void viewList()
{
    Console.Write("Would you like to view the list?");
    string viewDecision = Console.ReadLine();

    if (viewDecision == "Yes" || viewDecision == "yes")
    {
        printList();
    }
    else
    {
        anythingElse();
        
    }
}
void anythingElse()
{
    Console.Write("Is there anything else you would like to do?");
    string anythingElseDecision = Console.ReadLine();

    if (anythingElseDecision == "Yes" || anythingElseDecision == "yes")
    {
        Console.Write("Would you like to view the avilable functions again?");
        string viewFunctionsAgain = Console.ReadLine();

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
void addItem()
{
    Console.Write("Would you like to add an item to your list?");
    //Reading their input decision.
    string itemAdd = Console.ReadLine();
    //If they wish to add an item...
    if (itemAdd == "Yes" || itemAdd == "yes")
    {
        Console.Write("Please enter the item you wish to add: ");
        string item = Console.ReadLine();
        list.Add(item);
        Console.WriteLine("ITEM ADDED");
    }
    viewList();
}