using System.Collections.Generic;

namespace MorseCodePics
{
    public class AlphabetDictionary
    {
        public static Dictionary<char, bool[]> Alphabet;

        public static void Initialize()
        {
            Alphabet = new Dictionary<char, bool[]>
            {
                {'A', (new List<bool[]> {Dot, Dash}).Combine()},
                {'B', (new List<bool[]> {Dash, Dot, Dot, Dot}).Combine()},
                {'C', (new List<bool[]> {Dash, Dot, Dash, Dot}).Combine()},
                {'D', (new List<bool[]> {Dash, Dot, Dot}).Combine()},
                {'E', (new List<bool[]> {Dot}).Combine()},
                {'F', (new List<bool[]> {Dot, Dot, Dash, Dot}).Combine()},
                {'G', (new List<bool[]> {Dash, Dash, Dot}).Combine()},
                {'H', (new List<bool[]> {Dot, Dot, Dot, Dot}).Combine()},
                {'I', (new List<bool[]> {Dot, Dot}).Combine()},
                {'J', (new List<bool[]> {Dot, Dash, Dash, Dash}).Combine()},
                {'K', (new List<bool[]> {Dash, Dot, Dash}).Combine()},
                {'L', (new List<bool[]> {Dot, Dash, Dot, Dot}).Combine()},
                {'M', (new List<bool[]> {Dash, Dash}).Combine()},
                {'N', (new List<bool[]> {Dash, Dot}).Combine()},
                {'O', (new List<bool[]> {Dash, Dash, Dash}).Combine()},
                {'P', (new List<bool[]> {Dot, Dash, Dash, Dot}).Combine()},
                {'Q', (new List<bool[]> {Dash, Dash, Dot, Dash}).Combine()},
                {'R', (new List<bool[]> {Dot, Dash, Dot}).Combine()},
                {'S', (new List<bool[]> {Dot, Dot, Dot}).Combine()},
                {'T', (new List<bool[]> {Dash}).Combine()},
                {'U', (new List<bool[]> {Dot, Dot, Dash}).Combine()},
                {'V', (new List<bool[]> {Dot, Dot, Dot, Dash}).Combine()},
                {'W', (new List<bool[]> {Dot, Dash, Dash}).Combine()},
                {'X', (new List<bool[]> {Dash, Dot, Dot, Dash}).Combine()},
                {'Y', (new List<bool[]> {Dash, Dot, Dash, Dash}).Combine()},
                {'Z', (new List<bool[]> {Dash, Dash, Dot, Dot}).Combine()},
                {'0', (new List<bool[]> {Dash, Dash, Dash, Dash, Dash}).Combine()},
                {'1', (new List<bool[]> {Dot, Dash, Dash, Dash, Dash}).Combine()},
                {'2', (new List<bool[]> {Dot, Dot, Dash, Dash, Dash}).Combine()},
                {'3', (new List<bool[]> {Dot, Dot, Dot, Dash, Dash}).Combine()},
                {'4', (new List<bool[]> {Dot, Dot, Dot, Dot, Dash}).Combine()},
                {'5', (new List<bool[]> {Dot, Dot, Dot, Dot, Dot}).Combine()},
                {'6', (new List<bool[]> {Dash, Dot, Dot, Dot, Dot}).Combine()},
                {'7', (new List<bool[]> {Dash, Dash, Dot, Dot, Dot}).Combine()},
                {'8', (new List<bool[]> {Dash, Dash, Dash, Dot, Dot}).Combine()},
                {'9', (new List<bool[]> {Dash, Dash, Dash, Dash, Dot}).Combine()},
                {'.', (new List<bool[]> {Dot, Dash, Dot, Dash, Dot, Dash}).Combine()},
                {',', (new List<bool[]> {Dash, Dash, Dot, Dot, Dash, Dash}).Combine()},
                {'?', (new List<bool[]> {Dot, Dot, Dash, Dash, Dot, Dot}).Combine()},
                {'\'', (new List<bool[]> {Dot, Dash, Dash, Dash, Dash, Dot}).Combine()},
                {'!', (new List<bool[]> {Dash, Dot, Dash, Dot, Dash, Dash}).Combine()},
                {'/', (new List<bool[]> {Dash, Dot, Dot, Dash, Dot}).Combine()},
                {'\\', (new List<bool[]> {Dash, Dot, Dot, Dash, Dot}).Combine()},
                {'(', (new List<bool[]> {Dash, Dot, Dash, Dash, Dot}).Combine()},
                {')', (new List<bool[]> {Dash, Dot, Dash, Dash, Dot, Dash}).Combine()},
                {'&', (new List<bool[]> {Dot, Dash, Dot, Dot, Dot}).Combine()},
                {':', (new List<bool[]> {Dash, Dash, Dash, Dot, Dot, Dot}).Combine()},
                {';', (new List<bool[]> {Dash, Dot, Dash, Dot, Dash, Dot}).Combine()},
                {'=', (new List<bool[]> {Dash, Dot, Dot, Dot, Dash}).Combine()},
                {'+', (new List<bool[]> {Dot, Dash, Dot, Dash, Dot}).Combine()},
                {'-', (new List<bool[]> {Dash, Dot, Dot, Dot, Dot, Dash}).Combine()},
                {'_', (new List<bool[]> {Dot, Dot, Dash, Dash, Dot, Dash}).Combine()},
                {'"', (new List<bool[]> {Dot, Dash, Dot, Dot, Dash, Dot}).Combine()},
                {'$', (new List<bool[]> {Dot, Dot, Dot, Dash, Dot, Dot, Dash}).Combine()},
                {'@', (new List<bool[]> {Dot, Dash, Dash, Dot, Dash, Dot}).Combine()}
                //{'', (new List<bool[]> {}).Combine()}
            };
        }
        
        public static bool[] Dot => new[] {true};
        public static bool[] Dash => new[] {true, true, true};
        public static bool[] WordSpace => new [] {false, false, false, false, false, false, false};
        public static bool[] LetterSpace => new [] {false, false, false};
        public static bool[] InterLetterSpace => new [] {false};
    }
}
