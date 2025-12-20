using core;

namespace CodingChallenge.Tests;

public class OldPhoneKeypadTests
{
    private readonly IOldPhoneKeypad _oldPhoneKeypad = new OldPhoneKeypad();

    [Fact]
    public void OldPhonePad_SinglePress_ReturnsFirstLetter()
    {
        // Arrange
        string input = "2#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("A", result);
    }

    [Fact]
    public void OldPhonePad_DoublePress_ReturnsSecondLetter()
    {
        // Arrange
        string input = "33#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("E", result);
    }

    [Fact]
    public void OldPhonePad_TriplePress_ReturnsThirdLetter()
    {
        // Arrange
        string input = "222#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("C", result);
    }

    [Fact]
    public void OldPhonePad_FourPresses_CyclesBackToFirst()
    {
        // Arrange
        string input = "2222#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("A", result); // Cycles: 1=A, 2=B, 3=C, 4=A
    }

    [Fact]
    public void OldPhonePad_Backspace_RemovesLastCharacter()
    {
        // Arrange
        string input = "227*#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("B", result);
    }

    [Fact]
    public void OldPhonePad_MultipleBackspaces_RemovesMultipleCharacters()
    {
        // Arrange
        string input = "222***#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void OldPhonePad_BackspaceOnEmpty_DoesNothing()
    {
        // Arrange
        string input = "*#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void OldPhonePad_WithPause_ResetsSequence()
    {
        // Arrange
        string input = "222 2 22#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("CAB", result);
    }

    [Fact]
    public void OldPhonePad_ComplexExample_HELLO()
    {
        // Arrange
        string input = "4433555 555666#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("HELLO", result);
    }

    [Fact]
    public void OldPhonePad_SpaceKey_OutputsSpace()
    {
        // Arrange
        string input = "0#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal(" ", result);
    }

    [Fact]
    public void OldPhonePad_Button7_FourLetters()
    {
        // Arrange
        string input = "77777#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("P", result); // 1=P, 2=Q, 3=R, 4=S, 5=P (cycles)
    }

    [Fact]
    public void OldPhonePad_Button9_FourLetters()
    {
        // Arrange
        string input = "99999#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("W", result); // 1=W, 2=X, 3=Y, 4=Z, 5=W (cycles)
    }

    [Fact]
    public void OldPhonePad_MultipleButtons_CombinesLetters()
    {
        // Arrange
        string input = "444666#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("IO", result);
    }

    [Fact]
    public void OldPhonePad_Button1_SpecialCharacters()
    {
        // Arrange
        string input = "1#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("&", result);
    }

    [Fact]
    public void OldPhonePad_Button1_DoublePress()
    {
        // Arrange
        string input = "11#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("'", result);
    }

    [Fact]
    public void OldPhonePad_EmptyInput_ReturnsEmptyString()
    {
        // Arrange
        string input = "#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void OldPhonePad_NullInput_ThrowsArgumentNullException()
    {
        // Arrange
        string input = null!;
        
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _oldPhoneKeypad.OldPhonePad(input));
    }

    [Fact]
    public void OldPhonePad_BackspaceInMiddle_RemovesCorrectCharacter()
    {
        // Arrange
        string input = "222333*#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("C", result); // 222=C, 333=E, backspace removes E
    }

    [Fact]
    public void OldPhonePad_PauseBetweenSameButton_AllowsReuse()
    {
        // Arrange
        string input = "2 2 2#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("AAA", result); // Each 2 after pause = A
    }

    [Fact]
    public void OldPhonePad_SpaceKeyWithOtherKeys()
    {
        // Arrange
        string input = "22033#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("B E", result); // 22=B, 0=space, 33=E
    }

    [Fact]
    public void OldPhonePad_EmptyString_ReturnsEmpty()
    {
        // Arrange
        string input = "";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void OldPhonePad_OnlyHash_ReturnsEmpty()
    {
        // Arrange
        string input = "#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void OldPhonePad_OnlySpaces_ReturnsEmpty()
    {
        // Arrange
        string input = "   #";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void OldPhonePad_BackspaceOnly_ReturnsEmpty()
    {
        // Arrange
        string input = "*#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void OldPhonePad_BackspaceThenButton_ReturnsLetter()
    {
        // Arrange
        string input = "*2#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("A", result);
    }

    [Fact]
    public void OldPhonePad_ButtonThenBackspaces_ReturnsEmpty()
    {
        // Arrange
        string input = "22**#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void OldPhonePad_FourPresses_WrapsAround()
    {
        // Arrange
        string input = "2222#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("A", result); // Wrap-around on ABC
    }

    [Fact]
    public void OldPhonePad_Button7FourPresses_ReturnsLastLetter()
    {
        // Arrange
        string input = "7777#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("S", result); // 4-letter key end
    }

    [Fact]
    public void OldPhonePad_Button9FivePresses_WrapsAround()
    {
        // Arrange
        string input = "99999#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("W", result); // Wrap-around on WXYZ
    }

    [Fact]
    public void OldPhonePad_PauseBetweenSameButton_CAB()
    {
        // Arrange
        string input = "222 2 22#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("CAB", result);
    }

    [Fact]
    public void OldPhonePad_ComplexExample_HELLO()
    {
        // Arrange
        string input = "4433555 555666#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("HELLO", result);
    }

    [Fact]
    public void OldPhonePad_BackspaceAfterButton_B()
    {
        // Arrange
        string input = "227*#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("B", result);
    }

    [Fact]
    public void OldPhonePad_ComplexExample_TURING()
    {
        // Arrange
        string input = "8 88777444666*664#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("TURING", result);
    }

    [Fact]
    public void OldPhonePad_SingleSpaceKey_OutputsSpace()
    {
        // Arrange
        string input = "0#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal(" ", result); // Single output space
    }

    [Fact]
    public void OldPhonePad_MultipleSpaceKeysWithPauses_OutputsMultipleSpaces()
    {
        // Arrange
        string input = "0 0 0#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("   ", result); // Multiple output spaces, pause between 0s
    }

    [Fact]
    public void OldPhonePad_WrapAroundPlusSpace_OutputsLetterAndSpace()
    {
        // Arrange
        string input = "44440#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("I ", result); // Wrap-around + output space
    }

    [Fact]
    public void OldPhonePad_SameKeyRepeatedWithPauses_EEE()
    {
        // Arrange
        string input = "33 33 33#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("EEE", result); // Same key repeated with pauses
    }

    [Fact]
    public void OldPhonePad_TypeDeleteRepeat_A()
    {
        // Arrange
        string input = "2*2*2#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("A", result); // Type A, delete, type A, delete, type A
    }

    [Fact]
    public void OldPhonePad_MoreBackspacesThanChars_ReturnsEmpty()
    {
        // Arrange
        string input = "222***#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("", result); // More backspaces than chars
    }

    [Fact]
    public void OldPhonePad_Button1WithPauses_SpecialCharacters()
    {
        // Arrange
        string input = "1 11 111#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("&'(", result); // Only if mapping includes 1: & ' (
    }

    [Fact]
    public void OldPhonePad_VeryComplexExample_LongPhrase()
    {
        // Arrange
        string input = "222 2 22 7777 666 555 3 33 888 777 666 0 99966688*8 77733 0 4446665553#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("CAB SOLVED ONT WORE FILE", result);
    }

    [Fact]
    public void OldPhonePad_ButtonThenMultipleBackspaces_ReturnsEmpty()
    {
        // Arrange
        string input = "1****#";
        
        // Act
        string result = _oldPhoneKeypad.OldPhonePad(input);
        
        // Assert
        Assert.Equal("", result); // Type 1, then backspace 4 times (only 1 char to delete)
    }
}

