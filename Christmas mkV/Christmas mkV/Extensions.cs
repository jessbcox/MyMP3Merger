using System.Collections.Generic;
using System.Linq;

namespace Christmas_mkV
{
    public static class Extensions
    {
        public static ClsPerson GetPersonByID(this List<ClsPerson> mPeople, int id)
        {
            return mPeople.SingleOrDefault(p => p.ID == id);
        }

        public static ClsPerson GetPersonByPairID(this List<ClsPerson> mPeople, int id)
        {
            return mPeople.SingleOrDefault(p => p.PairID == id);
        }

        public static string AddPerson(this List<ClsPerson> mPeople, ClsPerson person)
        {
            person.ID = mPeople.Count;
            mPeople.Add(person);
            return person.Name;
        }

        public static void RemovePerson(this List<ClsPerson> mPeople, ClsPerson person)
        {
            mPeople.Remove(person);

            foreach (ClsPerson p in mPeople)
            {
                if (p.ID > person.ID)
                    p.ID--;

                if (p.PairID > person.ID)
                    p.PairID--;
            }
        }

        public static List<ClsPerson> Copy(this List<ClsPerson> mPeople)
        {
            return mPeople.Select(p => p.Copy()).ToList();
        }
    }
}
