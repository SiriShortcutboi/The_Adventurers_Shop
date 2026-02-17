using System;
public class Program
{
// PROJECT: THE ADVENTURER’S SHOP
// DESCRIPTION: A console-based shopping simulation

// ==========================================
// Number 1. GLOBAL VARIABLES & SCOPE
// ==========================================
// Global player gold (double)
// Global list for Shop Inventory and Player Inventory

static double playerGold = 200;
static string menuSelect = "1";



                                                // weapons 1, potions 2, Gear 3
static List<string> shopInventory = new List<string> {"Weapons", "Potions", "Gear"};

//might refactor this later, use broad for shop selection, use Specific for editing
//broad accesses specific 
static List<string> playerBroadInventory = new List<string> {"Weapons", "Potions", "Gear"};
static List<string> playerSpecificInventory = new List<string> {"Sword", "Healing", "Gear"};

	public static void Main()
	{
		Console.WriteLine("Hello World");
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
//might have to wrap in FOR LOOP
    {
        string userInput = "default1";
    Console.WriteLine("Welcome to the Adventurer's Shop");
    Console.WriteLine("Whats your fancy today?");
    Console.WriteLine("1. View Items" +
                    "\n2. Buy Item" +
                    "\n3. Sell Item" +
                    "\n4. View Inventory" +
                    "\n5. Exit ");

    userinput = Console.ReadLine();
    if (userInput == "")
        {      //reiterate to get a good result
            Console.WriteLine("What's that? I couldnt hear you before (please type only 1 number\n ...)");
            Console.WriteLine("Whats your fancy today?");
            userinput = Console.ReadLine();
            if ( userInput == "1")
            {
             Console.WriteLine("Here are my wares, take a gander!");
             for (int i; i < shopInventory.Max; i++) 
             {
              Console.WriteLine(shopInventory[i]);

             }

            }
        if (userInput == "1")
        {
            Console.WriteLine("Here are my wares, take a gander!");
            for (int i; i < shopInventory.Max; i++) 
            {
            Console.WriteLine(shopInventory[i]);

            }
            
        }


        }
    
    }
    // BuyItem()

    //SellItem()

    //ShowInventory()




//if you don't put this curly bracket at the very bottom, using System doesnt know that 
// this class also wants to use its logic as well
}
