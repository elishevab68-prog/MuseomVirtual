using BL;
using Microsoft.AspNetCore.Mvc;
using MuseumEntities;

namespace MuseumAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArtifactsController : ControllerBase
    {
        private readonly IArtifactBL _bl;

        public ArtifactsController(IArtifactBL bl)
        {
            _bl = bl;
        }

        [HttpGet]
        public List<Artifact> Get() => _bl.GetAll();

        [HttpGet("{id}")]
        public Artifact? Get(string id) => _bl.GetById(id);

        [HttpPost]
        public void Post([FromBody] Artifact artifact) => _bl.AddNew(artifact);

        [HttpPut("{id}")]
        public void Put(string id, [FromBody] Artifact artifact) => _bl.Update(id, artifact);

        [HttpDelete("{id}")]
        public void Delete(string id) => _bl.Delete(id);
    }
}