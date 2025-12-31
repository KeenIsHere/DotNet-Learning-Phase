// ==================================
// FILE NAME: FoodItem.cs
// PURPOSE: Data model representing a single food menu item
// USAGE: Used by FoodMenu.razor to store food information
// ==================================

namespace newProject2.Components.Models
{
    // -------------------------------
    // FOOD ITEM MODEL CLASS
    // -------------------------------
    
    // Defines the structure of a food item in the menu
    // Contains all information needed to display a dish
    public class FoodItem
    {
        // The name of the food item (e.g., "Pizza", "Burger")
        public string Name { get; set; } = string.Empty;
        
        // List of ingredients used in the dish
        // Displayed to help customers with dietary choices
        public string Ingredients { get; set; } = string.Empty;
        
        // Price of the item in dollars
        // Uses decimal for accurate currency calculations
        public decimal Price { get; set; }
        
        // Path to the food image file in wwwroot folder
        // Example: "/fooditem1.png"
        public string ImageUrl { get; set; } = string.Empty;
    }
}