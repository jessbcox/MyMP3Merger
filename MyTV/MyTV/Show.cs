using System.IO;
using System.Xml.Serialization;

namespace MyTV
{
    public class Session
    {
        public Show[] Shows { get; set; }
        public SessionType Type { get; set; }
        public int CurrentPosition { get; set; }
        public int MaxShows { get; set; }
        public string FilePath { get; set; }

        public void Save()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(Session));
            using (FileStream fs = new FileStream(FilePath, FileMode.Create))
                serializer.Serialize(fs, this);
        }
    }

    public class Show
    {
        public ShowType Type { get; set; }
        public string Name { get; set; }
        public string DirectoryName { get; set; }
        public Season[] SeasonList { get; set; }
        public Episode CurrentPosition { get; set; }
        public int PlayOrder { get; set; }
        public int Index { get; set; }
        public bool Skip { get; set; }

        public Episode GetFirstEpisode()
        {
            return new Episode
                   {
                       Season = 1,
                       EpisodeIndex = 0,
                       Name = SeasonList[0].Episodes[0].Name,
                       Position = 0
                   };
        }
    }

    public class Season
    {
        public int SeasonNum { get; set; }
        public string DirectoryName { get; set; }
        public Episode[] Episodes { get; set; }
    }

    public class Episode
    {
        public int Season { get; set; }
        public string Name { get; set; }
        public int EpisodeIndex { get; set; }
        public double Position { get; set; }
    }

    public enum ShowType
    {
        Sitcom,
        Hour,
        Full_Hour,
        Mini_Series,
        Special
    }

    public enum SessionType
    {
        Random,
        Repeating
    }
}
