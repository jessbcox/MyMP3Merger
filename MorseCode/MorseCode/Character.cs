using System.Collections.Generic;

namespace MorseCode
{
    public class Character
    {
        public int InnerSpaces = 1;
        public List<ISymbol> Symbols { get; set; }
    }
}
