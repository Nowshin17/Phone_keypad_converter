using System.Text;
using CodingChallenge.ConsoleApp.Core.Const;
using CodingChallenge.ConsoleApp.Interfaces;

namespace CodingChallenge.ConsoleApp.Core;

public class OldPhoneKeypad : IOldPhoneKeypad
{
    public string OldPhonePad(string input)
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


            if (ch == KeypadConstants.Pause)
            {
                i++;
                continue;
            }

            if (ch == KeypadConstants.BackSpace)
            {
                if (output.Length > 0)
                {
                    output.Remove(output.Length - 1, 1);
                }
                i++;
                continue;
            }

            if (ch == KeypadConstants.SpaceKey)
            {
                output.Append(' ');
                i++;
                continue;
            }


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