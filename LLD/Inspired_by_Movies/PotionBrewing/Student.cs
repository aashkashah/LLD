namespace LLD.Inspired_by_Movies.PotionBrewing
{
    public class Student
    {
        public string Name { get; set; }
        public House House { get; set;  }
        public int SkillLevel { get; set; } = 1;

        // store brewing history?
    }

    public enum House
    {
        Gryffindor = 1,
        Slytherin = 2,
        Ravenclaw = 3,
        Hufflepuff = 4,
    }
}
