using Microsoft.AspNetCore.Mvc;
using TransformersAPIJoslete.Models;

namespace TransformersAPIJoslete.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class TransformerController : Controller
    {

        private static List<TransformersAPI> transformers = new List<TransformersAPI>
        {
            new TransformersAPI { idTransformer = "1", nameTransformer = "Optimus Prime", Type = "Autobot" },
            new TransformersAPI { idTransformer = "2", nameTransformer = "Megatron", Type = "Decepticon" },
            new TransformersAPI  { idTransformer = "3", nameTransformer = "Bumblebee", Type = "Autobot" }
        };
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult<IEnumerable<TransformersAPI>> GetAll()
        {
            return Ok(transformers);
        }

    }
}
