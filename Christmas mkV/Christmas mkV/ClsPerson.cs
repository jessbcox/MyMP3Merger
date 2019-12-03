namespace Christmas_mkV
{
    public class ClsPerson
    {
        public string Name { get; set; }
        public int ID { get; set; }
        public int PairID { get; set; }

        public ClsPerson()
        {
            Name = "";
            ID = -1;
            PairID = -1;
        }

        public ClsPerson(string name)
        {
            Name = name;
            ID = -1;
            PairID = -1;
        }

        public ClsPerson(string name, int id)
        {
            Name = name;
            ID = id;
            PairID = -1;
        }

        public ClsPerson(string name, int id, int pairId)
        {
            Name = name;
            ID = id;
            PairID = pairId;
        }

        public ClsPerson Copy()
        {
            ClsPerson newPerson = new ClsPerson(Name, ID, PairID);

            return newPerson;
        }

        public string Serialize()
        {
            return ID + "," + Name + "," + PairID;
        }

        public void Deserialize(string serialStr)
        {
            string[] parts = serialStr.Split(',');

            ID = int.Parse(parts[0]);
            Name = parts[1];
            PairID = int.Parse(parts[2]);
        }

        public override bool Equals(object obj)
        {
            return ID == ((ClsPerson)obj)?.ID;
        }
    }
}
