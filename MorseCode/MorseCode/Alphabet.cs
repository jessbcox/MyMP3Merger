using System.Collections.Generic;

namespace MorseCode
{
    public class Alphabet
    {
        public static Dictionary<char, Character> LoadAlphabet()
        {
            Dictionary<char, Character> alphabet = new Dictionary<char, Character>();

            alphabet.Add('A', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dash()}});
            alphabet.Add('B', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dot(), new Dot(), new Dot()}});
            alphabet.Add('C', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dot(), new Dash(), new Dot()}});
            alphabet.Add('D', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dot(), new Dot()}});
            alphabet.Add('E', new Character() {Symbols = new List<ISymbol>() {new Dot()}});
            alphabet.Add('F', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dot(), new Dash(), new Dot()}});
            alphabet.Add('G', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dash(), new Dot()}});
            alphabet.Add('H', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dot(), new Dot(), new Dot()}});
            alphabet.Add('I', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dot()}});
            alphabet.Add('J', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dash(), new Dash(), new Dash()}});
            alphabet.Add('K', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dot(), new Dash()}});
            alphabet.Add('L', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dash(), new Dot(), new Dot()}});
            alphabet.Add('M', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dash()}});
            alphabet.Add('N', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dot()}});
            alphabet.Add('O', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dash(), new Dash()}});
            alphabet.Add('P', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dash(), new Dash(), new Dot()}});
            alphabet.Add('Q', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dash(), new Dot(), new Dash()}});
            alphabet.Add('R', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dash(), new Dot()}});
            alphabet.Add('S', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dot(), new Dot()}});
            alphabet.Add('T', new Character() {Symbols = new List<ISymbol>() {new Dash()}});
            alphabet.Add('U', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dot(), new Dash()}});
            alphabet.Add('V', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dot(), new Dot(), new Dash()}});
            alphabet.Add('W', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dash(), new Dash()}});
            alphabet.Add('X', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dot(), new Dot(), new Dash()}});
            alphabet.Add('Y', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dot(), new Dash(), new Dash()}});
            alphabet.Add('Z', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dash(), new Dot(), new Dot()}});
            alphabet.Add('1', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dash(), new Dash(), new Dash(), new Dash()}});
            alphabet.Add('2', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dot(), new Dash(), new Dash(), new Dash()}});
            alphabet.Add('3', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dot(), new Dot(), new Dash(), new Dash()}});
            alphabet.Add('4', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dot(), new Dot(), new Dot(), new Dash()}});
            alphabet.Add('5', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dot(), new Dot(), new Dot(), new Dot()}});
            alphabet.Add('6', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dot(), new Dot(), new Dot(), new Dot()}});
            alphabet.Add('7', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dash(), new Dot(), new Dot(), new Dot()}});
            alphabet.Add('8', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dash(), new Dash(), new Dot(), new Dot()}});
            alphabet.Add('9', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dash(), new Dash(), new Dash(), new Dot()}});
            alphabet.Add('0', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dash(), new Dash(), new Dash(), new Dash()}});
            alphabet.Add('.', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dash(), new Dot(), new Dash(), new Dot(), new Dash()}});
            alphabet.Add(',', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dash(), new Dot(), new Dot(), new Dash(), new Dash()}});
            alphabet.Add('?', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dot(), new Dash(), new Dash(), new Dot(), new Dot()}});
            alphabet.Add('\'', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dash(), new Dash(), new Dash(), new Dash(), new Dot()}});
            alphabet.Add('!', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dot(), new Dash(), new Dot(), new Dash(), new Dash()}});
            alphabet.Add('/', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dot(), new Dot(), new Dash(), new Dot()}});
            alphabet.Add(':', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dash(), new Dash(), new Dot(), new Dot(), new Dot()}});
            alphabet.Add(';', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dot(), new Dash(), new Dot(), new Dash(), new Dot()}});
            alphabet.Add('=', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dot(), new Dot(), new Dot(), new Dash()}});
            alphabet.Add('+', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dash(), new Dot(), new Dash(), new Dot()}});
            alphabet.Add('-', new Character() {Symbols = new List<ISymbol>() {new Dash(), new Dot(), new Dot(), new Dot(), new Dot(), new Dash()}});
            alphabet.Add('_', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dot(), new Dash(), new Dash(), new Dot(), new Dash()}});
            alphabet.Add('"', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dash(), new Dot(), new Dot(), new Dash(), new Dot()}});
            alphabet.Add('@', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dash(), new Dash(), new Dot(), new Dash(), new Dot()}});
            alphabet.Add('$', new Character() {Symbols = new List<ISymbol>() {new Dot(), new Dot(), new Dot(), new Dash(), new Dot(), new Dot(), new Dash()}});

            return alphabet;
        }
    }
}
