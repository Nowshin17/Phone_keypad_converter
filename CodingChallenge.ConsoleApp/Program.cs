using CodingChallenge.ConsoleApp.Core;
using CodingChallenge.ConsoleApp.Interfaces;
using CodingChallenge.ConsoleApp.Validation;

public class Program
{
    private static readonly IInputValidator _inputValidator = new InputValidator();
    private static readonly IOldPhoneKeypad _oldPhoneKeypad = new OldPhoneKeypad();
    
    public static void Main()
    {
        Console.WriteLine("Enter input for Old Phone Keypad (or 'exit' to quit):");
        
        while (true)
        {
            Console.Write("Input: ");
            string? input = Console.ReadLine();
            
            if (input == null || string.IsNullOrEmpty(input) || input.ToLower() == "exit")
            {
                break;
            }
            
            string? validationError = _inputValidator.ValidateInput(input);
            if (validationError != null)
            {
                Console.WriteLine($"Error: {validationError}");
                continue;
            }
            
            string result = _oldPhoneKeypad.OldPhonePad(input);
            Console.WriteLine($"Output: {result}");
            Console.WriteLine();
        }
    }
}

