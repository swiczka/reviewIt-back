using Microsoft.AspNetCore.Mvc;

namespace user_microservice.Controllers
{
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ErrorController : ControllerBase
    {
        [Route("/error")]
        public IActionResult HandleError()
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "Unexpected error occurred.");
        }
    }
}
