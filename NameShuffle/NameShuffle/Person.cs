using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NameShuffle
{
    public class Person
    {
        public string Name { get; }
        public string PairName { get; }
        public List<string> Exclusions { get; }

        public Person(string name)
        {
            Name = name;
            Exclusions = new List<string>();
        }

        public new string ToString()
        {
            return $"{Name} will buy for {PairName}";
        }

        public byte[] Serialize()
        {
            using (MemoryStream ms = new MemoryStream())
            {
                using (BinaryWriter bw = new BinaryWriter(ms))
                {
                    bw.Write(Name);
                    bw.Write(PairName.HasValue() ? "No Pair" : PairName);
                    
                    foreach (string exclusion in Exclusions)
                        bw.Write(exclusion);

                    bw.Write("EndOfPerson");
                }

                return ms.ToArray();
            }
        }
    }
    public class MyClass
    {

        public int Id { get; set; }
        public string Name { get; set; }

        public byte[] Serialize()
        {
            using (MemoryStream m = new MemoryStream())
            {
                using (BinaryWriter writer = new BinaryWriter(m))
                {
                    writer.Write(Id);
                    writer.Write(Name);
                }
                return m.ToArray();
            }
        }

        public static MyClass Desserialize(byte[] data)
        {
            MyClass result = new MyClass();
            using (MemoryStream m = new MemoryStream(data))
            {
                using (BinaryReader reader = new BinaryReader(m))
                {
                    result.Id = reader.ReadInt32();
                    result.Name = reader.ReadString();
                }
            }
            return result;
        }

    }
}
