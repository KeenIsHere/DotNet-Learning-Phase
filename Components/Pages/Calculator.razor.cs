using Microsoft.AspNetCore.Components;

namespace newProject2.Components.Pages
{
    // ============================================
    // PARTIAL CLASS (Week 8: Partial Classes)
    // ============================================
    
    /// <summary>
    /// Code-behind file for Calculator component
    /// Uses 'partial' keyword to split UI (.razor) and logic (.razor.cs)
    /// This keeps the UI markup separate from the C# logic
    /// Making code more organized and maintainable
    /// Inherits from ComponentBase (base class for all Blazor components)
    /// </summary>
    public partial class Calculator : ComponentBase
    {
        // ============================================
        // PROPERTIES (Week 3: OOP - Properties)
        // ============================================
        
        /// <summary>
        /// Property to store the first number entered by user
        /// decimal data type is used for accurate mathematical calculations
        /// protected access modifier - accessible within class and derived classes
        /// Auto-implemented property with get and set accessors
        /// </summary>
        protected decimal Number1 { get; set; }
        
        /// <summary>
        /// Property to store the second number entered by user
        /// decimal data type prevents floating-point precision errors
        /// Bound to input field using @bind directive
        /// </summary>
        protected decimal Number2 { get; set; }
        
        /// <summary>
        /// Property to store the calculation result
        /// Initial value is 0 (default initialization)
        /// This value is displayed in the UI using data binding
        /// </summary>
        protected decimal Result { get; set; } = 0;
        
        
        // ============================================
        // METHODS (Week 2: Methods & Week 8: Event Handling)
        // ============================================
        
        /// <summary>
        /// Method to perform addition operation
        /// Event handler for Add button @onclick event
        /// Uses arithmetic operator: + (Week 2)
        /// Access modifier: protected (accessible from .razor file)
        /// Return type: void (no return value)
        /// </summary>
        protected void Add()
        {
            // Perform addition using + operator (Week 2: Arithmetic Operators)
            // Takes Number1 and Number2 as operands
            // Store the result in Result property
            // UI automatically updates due to data binding
            Result = Number1 + Number2;
        }
        
        /// <summary>
        /// Method to perform subtraction operation
        /// Event handler for Subtract button @onclick event
        /// Uses arithmetic operator: - (Week 2)
        /// </summary>
        protected void Subtract()
        {
            // Perform subtraction using - operator
            // Number2 is subtracted from Number1
            // Order matters in subtraction: 10 - 5 = 5, not 5 - 10 = -5
            Result = Number1 - Number2;
        }
        
        /// <summary>
        /// Method to perform multiplication operation
        /// Event handler for Multiply button @onclick event
        /// Uses arithmetic operator: * (Week 2)
        /// </summary>
        protected void Multiply()
        {
            // Perform multiplication using * operator
            // Multiply Number1 by Number2
            // Order doesn't matter in multiplication: 5 * 10 = 10 * 5
            Result = Number1 * Number2;
        }
        
        /// <summary>
        /// Method to perform division operation
        /// Event handler for Divide button @onclick event
        /// Uses arithmetic operator: / (Week 2)
        /// Includes control flow (if statement) to handle division by zero
        /// Uses relational operator: != (not equal to)
        /// Uses ternary operator: condition ? trueValue : falseValue
        /// </summary>
        protected void Divide()
        {
            // Ternary operator (compact if-else):
            // Condition: Number2 != 0 (checks if Number2 is NOT equal to zero)
            // If true: Number1 / Number2 (perform division)
            // If false: 0 (set result to 0 to prevent error)
            // This prevents division by zero error
            Result = Number2 != 0 ? Number1 / Number2 : 0;
        }
    }
}
