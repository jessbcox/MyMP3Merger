using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NameShuffle
{
    public class Person
    {
        public static readonly string NoPairStr = "[No Pair]";
        public static readonly string EndOfPersonStr = "EndOfPerson";
        public string Name { get; }
        public string PairName { get; set; }
        public List<string> Exclusions { get; }

        public string PairStr => $"{Name} will buy for {PairName}";

        public Person(string name)
        {
            Name = name;
            PairName = NoPairStr;
            Exclusions = new List<string>();
        }

        public Person(List<string> list)
        {
            Name = list[0];
            PairName = list[1];

            foreach (string str in list.Skip(2))
                Exclusions.Add(str);
        }

        public byte[] Serialize()
        {
            using (MemoryStream ms = new MemoryStream())
            {
                using (BinaryWriter bw = new BinaryWriter(ms))
                {
                    bw.Write(Name);
                    bw.Write(PairName.HasValue() ? NoPairStr : PairName);
                    
                    foreach (string exclusion in Exclusions)
                        bw.Write(exclusion);

                    bw.Write(EndOfPersonStr);
                }

                return ms.ToArray();
            }
        }
    }
}
