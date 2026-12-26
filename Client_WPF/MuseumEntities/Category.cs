namespace MuseumEntities
{
    public class Category
    {
        public string Id { get; set; }
        public string Name { get; set; } = "";
        public string? ParentCategoryId { get; set; }
        public virtual Category? ParentCategory { get; set; }
        public virtual ICollection<Category> SubCategories { get; set; } = new List<Category>();
        public virtual ICollection<Artifact> Artifacts { get; set; } = new List<Artifact>();
    }
}

