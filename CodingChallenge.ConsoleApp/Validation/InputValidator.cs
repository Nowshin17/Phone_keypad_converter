using System;

namespace core
{
    public class InputValidator : IInputValidator
    {
        public string? ValidateInput(string input)
        {
          
            if (input == null)
            {
                return ErrorMessages.InputIsNull;
            }
            
           
            if (string.IsNullOrEmpty(input) || !input.EndsWith("#"))
            {
                return ErrorMessages.MustEndWithHash;
            }
            
        
            if (input.StartsWith("*"))
            {
                return ErrorMessages.CannotStartWithAsterisk;
            }
            
    
            foreach (char ch in input)
            {
                if (char.IsLetter(ch))
                {
                    return ErrorMessages.AlphabeticNotValid;
                }
            }
            
            return null; 
        }
    }
}

