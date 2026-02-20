using System;
using System.Collections.Generic;
public class Program
{
// PROJECT: THE ADVENTURER’S SHOP
// DESCRIPTION: A console-based shopping simulation

// ==========================================
// Number 1. GLOBAL VARIABLES & SCOPE
// ==========================================
// Global player gold (double)
// Global list for Shop Inventory and Player Inventory


    //global variables
    static string userInput = "default1";
    static double playerGold = 200;
    static string menuSelect = "1";

    static bool displayShopMenu = true;



                                                // weapons 1, potions 2, Gear 3
static List<string> shopInventory = new List<string> {"Weapons", "Potions", "Gear"};

//might refactor this later, use broad for shop selection, use Specific for editing
//broad accesses specific 
static List<string> playerBroadInventory = new List<string> {"1-Weapons", "2-Potions", "3-Gear"};
static List<string> playerSpecificInventory = new List<string> {"1-Sword", "2-Healing", "3-Chestplate"};

    public static void Main()
    {
        Console.WriteLine("Hello World of shopping");
        DisplayMenu();
    }

// ==========================================
// Number 8. METHODS:
// (Requirement: Use 4+ methods)
// ==========================================

// DisplayMenu(): Shows the main game options
// BuyItem(): Handles purchase logic and local price variables
// SellItem(): Handles removing items and adding gold
// ShowInventory(): Iterates through the player's collection
// DisplayMessage(string msg): Overloaded method for standard text
// DisplayMessage(string msg, ConsoleColor color): Overloaded method for colored //text

// ==========================================
// MAIN GAME LOOP
// ==========================================

// START Loop
    // Number 7. RANDOMIZATION
    // Generate random shop event (e.g., 10% discount day)
    
    // Number 2. INPUT/OUTPUT & Number 4. STRING METHODS
    // Use .Trim() and .ToLower() on user input to navigate the menu
    
    // Number 10. TRY/CATCH & Number 3. PARSING
    // TRY
        // Get user choice via Console.ReadLine()
        // Use int.Parse() or TryParse() to convert choice
    // CATCH
        // Display "Invalid input" message if parsing fails

    // Number 5. CONDITIONAL LOGIC & Number 6. ARITHMETIC
    // IF choice == BuyItem
        // Number 9. ARRAYS & LISTS
        // Use a FOREACH loop to list available items
        
        // IF playerGold >= itemPrice
            // Number 6. COMPOUND OPERATORS
            // playerGold -= itemPrice
            // Add item to List<inventory>
            // IF purchaseCount % 3 == 0, apply "Loyalty Discount"
        // ELSE
            // Display "Not enough gold"
            
    // Number 2. STRING INTERPOLATION
    // Display: $"You have {gold} gold left.\n"

// END Loop when user selects Exit


//shows Main game options

//maybe turn VOID to INT or STRING later on
public static void DisplayMenu()
{
    // main shop loop
    while (displayShopMenu)
    {
        userInput = "default1";
        Console.WriteLine("Welcome to the Adventurer's Shop");
        Console.WriteLine("Whats your fancy today?");
        Console.WriteLine("1-View Items" +
                        "\n2-Buy Item" +
                        "\n3-Sell Item" +
                        "\n4-View Inventory" +
                        "\n5-Exit ");

        try
        {
            userInput = Console.ReadLine()?.Trim().ToLower();

            if (string.IsNullOrEmpty(userInput)) //catch empty returns
                {
                Console.WriteLine("What's that? I couldnt hear you before (please type only 1 number\n ...)");
                Console.WriteLine("Whats your fancy today?");
                userInput = Console.ReadLine();
                }
        }

        catch (Exception ex)
            {
            Console.WriteLine("An error occurred: " + ex.Message + " Sorry pal I didn't hear you");
            Console.WriteLine("What'd you say? (select by entering a number)");
            }


        if ( userInput == "1")//normal function if user enters 1
        {
            Console.WriteLine("Here are my wares, take a gander! (Once you know the item you " 
            +"want, remember the number and \nselect 2-BUY in the main Shop Menu");
                                                //use count to iterate through as many 
            for (int i = 0; i < shopInventory.Count; i++) //shop items as available
            //dont use list.Max because it grabs the highest value contained, not the size of the list
            {
            Console.WriteLine(shopInventory[i]);
            Console.WriteLine("Press Enter to return to main Shop Menu");
            }
            Console.ReadKey();
        }

        if (userInput == "1")
        {
            Console.WriteLine("Here are my wares, take a gander! (Once you know the item you " 
             +"want, remember the number and \nselect 2-BUY in the main Shop Menu");
            for (int i = 0; i < shopInventory.Count; i++) 
            {
            Console.WriteLine(shopInventory[i]);
            }
             Console.WriteLine("Press Enter to return to main Shop Menu");
            Console.ReadKey();
        }

        // REMINDER create selction logic for Menus 2 through 4, 1 and 5 have been created

        if (userInput == "5")
        {
            Console.WriteLine("Thank you for visiting The Adventurer's Shop");
            displayShopMenu = false;
        
            }
            
        }  //LOOP inside Display method ends

        } //Displaymenu method ends

    // BuyItem()

    //SellItem()

    //ShowInventory()

}//this is the end, the far reaches of Program.cs
    //if you don't put this curly bracket at the very bottom, using System doesnt know that 
    // other class methods also want to use its logic as well  