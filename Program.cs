using System;
using System.Linq;
using core;

public class Program
{
    private static readonly IInputValidator _inputValidator = new InputValidator();
    
    public static void Main()
    {
        Console.WriteLine("Enter input for Old Phone Keypad (or 'exit' to quit):");
        
        while (true)
        {
            Console.Write("Input: ");
            string input = Console.ReadLine();
            
            //if User wannts to quit the system
            if (string.IsNullOrEmpty(input) || input.ToLower() == "exit")
            {
                break;
            }
            
            //here I am validating all the invalid inputs
            string validationError = _inputValidator.ValidateInput(input);
            if (validationError != null)
            {
                Console.WriteLine($"Error: {validationError}");
                continue;
            }
            
            string result = OldPhoneKeypad.OldPhonePad(input);
            Console.WriteLine($"Output: {result}");
            Console.WriteLine();
        }
    }
}

