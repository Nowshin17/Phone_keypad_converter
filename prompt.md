# Prompt Documentation
I have Used multiple Ai tool for optimize my code ex chatGPT, cussor. Here are all my Prompt: 

Prompt 1 — Initial idea to train AI tool

 I will take input a string (consisting of digits from 1 to 9). Every letter of the string will convert to a letter based on phone keypad rules.

If the input string contains numeric numbers 2–9, then:
	•	For 2 (1–3 presses) the letter will be: a then b then c
	•	For 3 (1–3 presses) the letter will be: d then e then f
	•	Similarly for 4, 5, 6, 7, 8, 9 following the alphabet mapping.

	The input string may contain these as well:
	•	Space " " (ignore / skip / start again / reset sequence)
	•	real ' ' (space character) is ignored (not treated as output space)
	•	Digit 0 (represents space in output)
	•	* (backspace – removes last character)
	•	# (end of input)

⸻

Prompt 2 — Each digit should be converted into corresponding alphabet characters.

The conversion mapping will be like this :
	•	Digit 1 maps to letters &, ', (
	•	Digit 2 maps to letters a, b, c
	•	Digit 3 maps to letters d, e, f
	•	Digit 4 maps to letters g, h, i
	•	Digit 5 maps to letters j, k, l
	•	Digit 6 maps to letters m, n, o
	•	Digit 7 maps to letters p, q, r, s
	•	Digit 8 maps to letters t, u, v
	•	Digit 9 maps to letters w, x, y, z

For each digit, iterate through its corresponding letters in order.

⸻

Prompt 3 —  there are some Conversion Rules:
	•	Repeated digits represent multiple key presses
	•	"2" → A
	•	"22" → B
	•	"222" → C
	•	The number of repetitions determines which letter is selected
	•	If presses exceed the available letters, cycle back to the beginning
	•	A space " " in input should reset grouping (pause) and should NOT add a space to output
	•	Digit 0 should add a real space to output
	•	* removes the last added character (backspace)
	•	# ends processing immediately

Examples:
	•	OldPhonePad(“33#”) → E
	•	OldPhonePad(“227*#”) → B
	•	OldPhonePad(“4433555 555666#”) → HELLO


⸻

Prompt 4 — Make code reusable with files

Make OldPhoneKeypad function in a separate file and call it from Program.cs, so the OldPhoneKeypad class is reusable.

⸻

Prompt 5 — Add input validation from user input

Take input from user and validate accordingly:
	1.	Input should end with "#" otherwise show error message: “Need to end with #”
	2.	Input will only take numeric numbers, special characters, and space. If alphabetic letters exist, show error: “Alphabetic number is not valid”
	3.	User cannot input where input starts with "*"

⸻

Prompt 6 — Centralize error messages

Error message will be centerlize,  where all constant error messages will be stored.
Example: InputIsNull = "Input cannot be null";

⸻

Prompt 7 — Backspace safety

Add validation before backspacing:
	•	Check output.Length > 0 before removing last character.

⸻

Prompt 8 — Update README instructions

Update README file with:
	1.	Input instruction: valid inputs
	2.	Keypad layout
	3.	How it works: 1 to 0 numeric mapping, space resets grouping, 0 is output space, backspace works, # ends
	4.	Provide 6 input and output examples
	5.	Project structure
	6.	Error handling
	7.	Instruction how user can run the project (Git + C# run in an editor)

Prompt 9 — Improvement

What improvement needed to make a clean, structure code, 

⸻