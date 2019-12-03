using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MorseCode
{
    class Program
    {
        static void Main(string[] args)
        {
            string some = File.ReadAllText(@"C:\temp\TestFiles\RegexTest.txt");//"0123456789 !@#$%^&*() -_=+ [{]}\\| \t ;:'\" ,<.>/?\r\n";

            var some2 = some.Encode();
        }
    }
}
