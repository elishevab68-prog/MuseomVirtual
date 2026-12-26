namespace MuseumEntities
{
    public class Creator
    {
        public string Id { get; set; }
        public string FullName { get; set; } = "";
        public int BirthYear { get; set; }
        public string Country { get; set; } = "";
        public string Biography { get; set; } = "";
        public bool IsActive { get; set; }

    }
}

