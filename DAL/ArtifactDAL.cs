using DAL.Context;
using MuseumEntities;

namespace DAL
{
    public class ArtifactDAL : IArtifactDAL
    {
        public List<Artifact> GetAll()
        {
            using var context = new MuseumContext();
            return context.Artifacts.ToList();
        }

        public Artifact? GetById(string id)
        {
            using var context = new MuseumContext();
            return context.Artifacts.FirstOrDefault(a => a.Id == id);
        }

        public bool AddNew(Artifact artifact)
        {
            using var context = new MuseumContext();
            context.Artifacts.Add(artifact);
            context.SaveChanges();
            return true;
        }

        public bool Update(string id, Artifact artifact)
        {
            using var context = new MuseumContext();
            var existing = context.Artifacts.FirstOrDefault(a => a.Id == id);
            if (existing == null)
            {
                return false;
            }

            context.Entry(existing).CurrentValues.SetValues(artifact);
            existing.Id = id;
            context.SaveChanges();
            return true;
        }

        public bool Delete(string id)
        {
            using var context = new MuseumContext();
            var existing = context.Artifacts.FirstOrDefault(a => a.Id == id);
            if (existing == null)
            {
                return false;
            }

            context.Artifacts.Remove(existing);
            context.SaveChanges();
            return true;
        }
    }
}