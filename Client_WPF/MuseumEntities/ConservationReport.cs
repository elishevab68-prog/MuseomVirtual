namespace MuseumEntities
{
    public class ConservationReport
    {
        public string Id { get; set; }
        public string ArtifactId { get; set; }
        public virtual Artifact? Artifact { get; set; }
        public DateTime ReportDate { get; set; }
        public string PhysicalCondition { get; set; } = "";
        public bool NeedsRestoration { get; set; }
        public string Notes { get; set; } = "";
    }

}

