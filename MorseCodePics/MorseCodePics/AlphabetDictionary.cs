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
                {'A', (new List<bool[]> {dot, dash}).Combine()},
                {'B', (new List<bool[]> {dash, dot, dot, dot}).Combine()},
                {'C', (new List<bool[]> {dash, dot, dash, dot}).Combine()},
                {'D', (new List<bool[]> {dash, dot, dot}).Combine()},
                {'E', (new List<bool[]> {dot}).Combine()},
                {'F', (new List<bool[]> {dot, dot, dash, dot}).Combine()},
                {'G', (new List<bool[]> {dash, dash, dot}).Combine()},
                {'H', (new List<bool[]> {dot, dot, dot, dot}).Combine()},
                {'I', (new List<bool[]> {dot, dot}).Combine()},
                {'J', (new List<bool[]> {dot, dash, dash, dash}).Combine()},
                {'K', (new List<bool[]> {dash, dot, dash}).Combine()},
                {'L', (new List<bool[]> {dot, dash, dot, dot}).Combine()},
                {'M', (new List<bool[]> {dash, dash}).Combine()},
                {'N', (new List<bool[]> {dash, dot}).Combine()},
                {'O', (new List<bool[]> {dash, dash, dash}).Combine()},
                {'P', (new List<bool[]> {dot, dash, dash, dot}).Combine()},
                {'Q', (new List<bool[]> {dash, dash, dot, dash}).Combine()},
                {'R', (new List<bool[]> {dot, dash, dot}).Combine()},
                {'S', (new List<bool[]> {dot, dot, dot}).Combine()},
                {'T', (new List<bool[]> {dash}).Combine()},
                {'U', (new List<bool[]> {dot, dot, dash}).Combine()},
                {'V', (new List<bool[]> {dot, dot, dot, dash}).Combine()},
                {'W', (new List<bool[]> {dot, dash, dash}).Combine()},
                {'X', (new List<bool[]> {dash, dot, dot, dash}).Combine()},
                {'Y', (new List<bool[]> {dash, dot, dash, dash}).Combine()},
                {'Z', (new List<bool[]> {dash, dash, dot, dot}).Combine()},
                {'0', (new List<bool[]> {dash, dash, dash, dash, dash}).Combine()},
                {'1', (new List<bool[]> {dot, dash, dash, dash, dash}).Combine()},
                {'2', (new List<bool[]> {dot, dot, dash, dash, dash}).Combine()},
                {'3', (new List<bool[]> {dot, dot, dot, dash, dash}).Combine()},
                {'4', (new List<bool[]> {dot, dot, dot, dot, dash}).Combine()},
                {'5', (new List<bool[]> {dot, dot, dot, dot, dot}).Combine()},
                {'6', (new List<bool[]> {dash, dot, dot, dot, dot}).Combine()},
                {'7', (new List<bool[]> {dash, dash, dot, dot, dot}).Combine()},
                {'8', (new List<bool[]> {dash, dash, dash, dot, dot}).Combine()},
                {'9', (new List<bool[]> {dash, dash, dash, dash, dot}).Combine()},
                {'.', (new List<bool[]> {dot, dash, dot, dash, dot, dash}).Combine()},
                {',', (new List<bool[]> {dash, dash, dot, dot, dash, dash}).Combine()},
                {'?', (new List<bool[]> {dot, dot, dash, dash, dot, dot}).Combine()},
                {'\'', (new List<bool[]> {dot, dash, dash, dash, dash, dot}).Combine()},
                {'!', (new List<bool[]> {dash, dot, dash, dot, dash, dash}).Combine()},
                {'/', (new List<bool[]> {dash, dot, dot, dash, dot}).Combine()},
                {'\\', (new List<bool[]> {dash, dot, dot, dash, dot}).Combine()},
                {'(', (new List<bool[]> {dash, dot, dash, dash, dot}).Combine()},
                {')', (new List<bool[]> {dash, dot, dash, dash, dot, dash}).Combine()},
                {'&', (new List<bool[]> {dot, dash, dot, dot, dot}).Combine()},
                {':', (new List<bool[]> {dash, dash, dash, dot, dot, dot}).Combine()},
                {';', (new List<bool[]> {dash, dot, dash, dot, dash, dot}).Combine()},
                {'=', (new List<bool[]> {dash, dot, dot, dot, dash}).Combine()},
                {'+', (new List<bool[]> {dot, dash, dot, dash, dot}).Combine()},
                {'-', (new List<bool[]> {dash, dot, dot, dot, dot, dash}).Combine()},
                {'_', (new List<bool[]> {dot, dot, dash, dash, dot, dash}).Combine()},
                {'"', (new List<bool[]> {dot, dash, dot, dot, dash, dot}).Combine()},
                {'$', (new List<bool[]> {dot, dot, dot, dash, dot, dot, dash}).Combine()},
                {'@', (new List<bool[]> {dot, dash, dash, dot, dash, dot}).Combine()}
                //{'', (new List<bool[]> {}).Combine()}
            };
        }
        
        private static bool[] dot => new[] {true};
        private static bool[] dash => new[] {true, true, true};
    }
}
