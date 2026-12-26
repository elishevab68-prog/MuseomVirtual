using DAL;
using MuseumEntities;

namespace BL
{
    public class ArtifactBL : IArtifactBL
    {
        private readonly IArtifactDAL _artifactDal;

        public ArtifactBL(IArtifactDAL artifactDal)
        {
            _artifactDal = artifactDal;
        }

        public List<Artifact> GetAll() => _artifactDal.GetAll();
        public Artifact? GetById(string id) => _artifactDal.GetById(id);
        public bool AddNew(Artifact artifact) => _artifactDal.AddNew(artifact);
        public bool Update(string id, Artifact artifact) => _artifactDal.Update(id, artifact);
        public bool Delete(string id) => _artifactDal.Delete(id);
    }
}