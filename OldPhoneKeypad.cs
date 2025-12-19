using System;
using System.Text;
using core;

public class OldPhoneKeypad
{

    public static string OldPhonePad(string input)
    {
        if (input == null)
        {
            throw new ArgumentNullException(nameof(input), "Input cannot be null");
        }
        
        var output = new StringBuilder();
        int i = 0;

        while (i < input.Length)
        {
            char ch = input[i];

            if (ch == KeypadConstants.SendKey) break;

            if (ch == KeypadConstants.BackSpace)
            {
                if (output.Length > 0) output.Length -= 1; // removing the last char
                i++;
                continue;
            }

            if (ch == KeypadConstants.SpaceKey)
            {
                output.Append(' ');
                i++;
                continue;
            }

            //  ignore real spaces
            if (ch == KeypadConstants.Pause)
            {
                i++;
                continue;
            }

            // Count repeated presses
            int count = 0;
            while (i < input.Length && input[i] == ch)
            {
                count++;
                i++;
            }

            if (KeypadConstants.KeysValues.TryGetValue(ch, out var letters))
            {
                int index = (count - 1) % letters.Length;
                output.Append(letters[index]);
            }
           
        }

        return output.ToString();
    }
}

