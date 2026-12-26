using MuseumEntities;

namespace DAL
{
    public interface IArtifactDAL
    {
        List<Artifact> GetAll();
        Artifact? GetById(string id);
        bool AddNew(Artifact artifact);
        bool Update(string id, Artifact artifact);
        bool Delete(string id);
    }
}