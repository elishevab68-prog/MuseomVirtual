namespace MuseumEntities
{
    public class Location
    {
        public string Id { get; set; }
        public string Name { get; set; } = "";
        public string RoomType { get; set; } = "";
        public string SecurityLevel { get; set; } = "";
        public bool ClimateControlled { get; set; }
    }
}

