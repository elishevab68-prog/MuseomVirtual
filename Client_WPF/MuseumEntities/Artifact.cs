using System.ComponentModel.DataAnnotations;

namespace MuseumEntities
{
    public class Artifact
    {
        [Key]
        public string Id { get; set; }
        [MaxLength(120)]
        public string Name { get; set; } = "";
        public int CreationYear { get; set; }
        public decimal EstimatedValue { get; set; }
        public string Description { get; set; } = "";
        public string CategoryId { get; set; }
        public virtual Category? Category { get; set; }

        public string EraId { get; set; }
        public virtual Era? Era { get; set; }

        public string CreatorId { get; set; }
        public virtual Creator? Creator { get; set; }

        public string LocationId { get; set; }
        public virtual Location? Location { get; set; }
        public string SecurityStatus { get; set; } = "";

    }
}

