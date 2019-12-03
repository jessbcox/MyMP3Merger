using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MorseCode
{
    public static class Functions
    {
        public static Paragraph Encode(this string _str)
        {//TODO: Question user for clarification
            Paragraph p = new Paragraph();

            Regex regexToReplace = new Regex(@"[\#\%\^\&\*\(\)\\\|\<\>\[\]\{\}\\]");
            Regex regexToKeep = new Regex(@"[\.\,\?\'\!\/\:\;\=\+\-_\""\@\$\s]");

            MatchCollection matches = regexToKeep.Matches(_str);
            string _str_rep = regexToReplace.Replace(_str, "");

            return p;
        }
    }
}
