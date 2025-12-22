# Old Phone Keypad Converter

A C# console application that converts old phone keypad input sequences into text output, simulating the behavior of traditional mobile phone keypads.


## 1. Input Instructions: Valid Inputs

### Valid Input Characters:
- **Numbers 0-9**: Used for typing letters and spaces
- **Space (` `)**: Acts as a pause to reset the sequence
- **Asterisk (`*`)**: Backspace key (removes last character)
- **Hash (`#`)**: Send key (must be at the end of input)

### Input Rules:
-  Input **must end with `#`** (send key)
-  Input **cannot start with `*`** (backspace)
-  **Alphabetic characters are not allowed**
- Only valid keypad characters (0-9, *, #, space) are accepted
- Empty input or null input will result in an error

### Example Valid Inputs:
```
"33#"
"227*#"
"4433555 555666#"
"8 88777444666*664#"
"0#"
"22 2 22#"
```
---

## 2. Keypad Layout

| Button | Letters/Function |
|--------|------------------|
| 1 | &'( |
| 2 | ABC |
| 3 | DEF |
| 4 | GHI |
| 5 | JKL |
| 6 | MNO |
| 7 | PQRS |
| 8 | TUV |
| 9 | WXYZ |
| 0 | Space character (outputs a space) |
| * | Backspace (removes last character) |
|   | space character acts as a resets the sequence|
| # | Send (terminates input and returns result) |

---

## 3. How It Works

### Numeric Buttons (1-9):
- **Single Press**: Pressing a button once selects the **first letter**
  - Example: `2` → **A**
- **Multiple Presses**: Pressing the same button multiple times cycles through its letters
  - Example: `22` → **B** (second letter)
  - Example: `222` → **C** (third letter)
  - Example: `2222` → **A** (cycles back to first letter)

### Space (` `) - Reset Functionality:
- A **space character acts as a pause** that **resets the sequence**
- After a space, you can press the **same button again** to start a new sequence
- This allows typing multiple letters from the same button
- Example: `"222 2 22#"` → **CAB**
  - `222` = C (third letter of ABC)
  - ` ` = pause/reset
  - `2` = A (first letter of ABC, sequence reset)
  - ` ` = pause/reset
  - `22` = B (second letter of ABC, sequence reset)

### Backspace (`*`):
- Removes the **last character** from the output
- If output is empty, backspace does nothing
- Can be used multiple times to remove multiple characters
- Example: `"227*#"` → Press 2 twice = B, press 7 once = P, backspace removes P = **B**

### Send (`#`):
- **Must be at the end** of every input
- Terminates input processing
- Returns the final converted text output
- Processing stops when `#` is encountered

### Complete Flow:
```
Input: "4433555 555666#"
Processing:
- 44 → H (4 pressed twice = second letter of GHI)
- 33 → E (3 pressed twice = second letter of DEF)
- 555 → L (5 pressed three times = third letter of JKL)
- [space] → Reset sequence
- 555 → L (5 pressed three times again, sequence reset)
- 666 → O (6 pressed three times = third letter of MNO)
- # → End
Output: "HELLO"
```
---

## 4. Input/Output Examples

### Example 1:
```
Input:  "4433555 555666#"
Output: "HELLO"
Explanation:
- 44 = H (4 twice = second letter of GHI)
- 33 = E (3 twice = second letter of DEF)
- 555 = L (5 three times = third letter of JKL)
- [space] = Reset
- 555 = L (5 three times again, sequence reset)
- 666 = O (6 three times = third letter of MNO)
```
### Example 2:
```
Input:  "8 88777444666*664#"
Output: "TURING"
Explanation:
- 8 = T (8 once = first letter of TUV)
- [space] = Reset (allows pressing 8 again)
- 88 = U (8 twice = second letter of TUV)
- 777 = R (7 three times = third letter of PQRS)
- 444 = I (4 three times = third letter of GHI)
- 666 = N (6 three times = third letter of MNO)
- * = Backspace removes the last character (N)
- 664 = After backspace, 6 twice = M, then 4 once = G

```

---

## 5. Project Structure

```
CodingChallenge/
├── prompt.md                     # Ai prompt documentation 
│
├── CodingChallenge.ConsoleApp/   # Main console application project
│   ├── Program.cs                # Main entry point and console interface
│   ├── CodingChallenge.ConsoleApp.csproj  # Project configuration file
│   │
│   ├── core/
│   │   ├── const/
│   │   │   └── KeypadConstants.cs  # Keypad mappings and constants (1-9 letters, special keys)
│   │   └── OldPhoneKeypad.cs       # Core conversion logic (OldPhonePad method) and Solution file
│   │
│   ├── interface/
│   │   ├── IInputValidator.cs      # Validation interface contract
│   │   └── IOldPhoneKeypad.cs      # Keypad interface contract
│   │
│   ├── Validation/
│   │   ├── ErrorMessages.cs        # Error message constants
│   │   └── InputValidator.cs       # Input validation service
│   │
│   └── bin/                       # Compiled output (Debug/Release)
│       └── Debug/
│           └── net10.0/
│               └── CodingChallenge.ConsoleApp  # Executable file
│
└── CodingChallenge.Tests/         # Unit tests project
    └── OldPhoneKeypadTests.cs     # Test cases
```

### Key Files:
- **Program.cs**: Handles user input/output, calls validation and conversion
- **OldPhoneKeypad.cs**: Contains the main `OldPhonePad()` method that converts input to output
- **InputValidator.cs**: Validates input according to rules
- **KeypadConstants.cs**: Defines keypad button mappings (1-9 letters, special keys)
- **ErrorMessages.cs**: Centralized error messages
- **prompt.md**: Documentation of the development process, I have used multipple Ai tool(ChatGPT,cursor), here including all  prompts used to optimize and refine the code implementation

---

## 6. Error Handling

The application includes comprehensive error handling and validation:

### Validation Errors:
1. **Null Input**: 
   - Error: "Input cannot be null"
   - Throws `ArgumentNullException` in OldPhonePad method

2. **Missing Send Key (`#`)**:
   - Error: "Need to end with #"
   - Input must end with `#` to process

3. **Invalid Starting Character**:
   - Error: "Input cannot start with *"
   - Input cannot begin with backspace

4. **Alphabetic Characters**:
   - Error: "Alphabetic number is not valid"
   - Only numeric and special characters allowed

5. **Empty Input**:
   - Error: "Need to end with #"
   - Empty strings are rejected

### Error Flow:
```
User Input → InputValidator.ValidateInput() → Error Message (if invalid)
           → OldPhoneKeypad.OldPhonePad() → Output (if valid)
```

### Example Error Scenarios:
```
Input: "33"           → Error: "Need to end with #"
Input: "*33#"         → Error: "Input cannot start with *"
Input: "33a#"         → Error: "Alphabetic number is not valid"
Input: null           → Error: "Input cannot be null"
```

---

## 7. How to Run the Project

### Prerequisites:
- **Git** installed on your system
- **.NET SDK 10.0** or later installed
- A code editor (Visual Studio, Visual Studio Code, Rider, etc.)

### Step 1: Clone the Repository
```bash
git clone https://github.com/Nowshin17/Phone_keypad_converter.git
cd CodingChallenge
```

### Step 2: Verify .NET Installation
```bash
dotnet --version
```
Should display: `10.0.x` or higher

### Step 3: Restore Dependencies
```bash
dotnet restore
```

### Step 4: Build the Project
```bash
dotnet build
```

### Step 5: Run the Application

**Option A: Using dotnet run**
```bash
dotnet run
```

**Option B: Run the executable directly**
```bash
./bin/Debug/net10.0/CodingChallenge
```

**Option C: Run in Visual Studio / Visual Studio Code**
1. Open the solution file `CodingChallenge.sln` in your editor
2. Press `F5` (Visual Studio) or use the Run button
3. Or use the terminal in VS Code: `dotnet run`

### Step 6: Using the Application
1. The application will prompt: `"Enter input for Old Phone Keypad (or 'exit' to quit):"`
2. Enter your input sequence (must end with `#`)
3. Press Enter to see the output
4. Type `exit` or press Enter with empty input to quit

### Example Session:
```
Enter input for Old Phone Keypad (or 'exit' to quit):
Input: 33#
Output: E

Input: 227*#
Output: B

Input: exit
```

### Troubleshooting:
- **"dotnet: command not found"**: Install .NET SDK from [dotnet.microsoft.com](https://dotnet.microsoft.com/download)
- **Build errors**: Ensure you're in the project root directory
- **Permission denied**: On Linux/Mac, you may need `chmod +x bin/Debug/net10.0/CodingChallenge`

---

========================================
###  Test Run Summary
========================================
### Troubleshooting:
- **"dotnet: command not found"**: Install .NET SDK from [dotnet.microsoft.com](https://dotnet.microsoft.com/download)
- **Build errors**: Ensure you're in the project root directory
- **Permission denied**: On Linux/Mac, you may need `chmod +x bin/Debug/net10.0/CodingChallenge`

---

========================================
###  Test Run Summary
========================================
### Troubleshooting:
- **"dotnet: command not found"**: Install .NET SDK from [dotnet.microsoft.com](https://dotnet.microsoft.com/download)
- **Build errors**: Ensure you're in the project root directory
- **Permission denied**: On Linux/Mac, you may need `chmod +x bin/Debug/net10.0/CodingChallenge`

---


========================================
###  Test Run Report
========================================
Total Tests: 1
Passed: 1
Failed: 0
Skipped: 0
Result: SUCCEEDED
Test Execution Time: 0.05s (54ms)
Total Time (including build): 1.08s (1082ms)
========================================
========================================
