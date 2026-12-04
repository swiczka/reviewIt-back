using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using review_microservice.Dtos;
using review_microservice.Interfaces;

namespace review_microservice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        private readonly IDiscogsService _discogsService;
        private readonly ILogger<SearchController> _logger;

        public SearchController(IDiscogsService discogsService, ILogger<SearchController> logger)
        {
            _discogsService = discogsService;
            _logger = logger;
        }

        [HttpGet("discogs")]
        public async Task<ActionResult<PagedResponseDto<DiscogsSearchItemDto>>> SearchDiscogs(
            [FromQuery] string q,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return BadRequest("Query parameter 'q' is required.");
            }

            try
            {
                var result = await _discogsService.SearchAsync(q, page, pageSize);
                return Ok(result);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Discogs search failed for query {Query}", q);
                return StatusCode(StatusCodes.Status502BadGateway, "Error while calling Discogs API.");
            }
        }

        [HttpGet("discogs/master/{id:int}")]
        public async Task<ActionResult<DiscogsMasterDetailDto>> GetDiscogsMaster(int id)
        {
            try
            {
                var master = await _discogsService.GetMasterByIdAsync(id);
                if (master == null)
                {
                    return NotFound($"Discogs master with id {id} not found.");
                }

                return Ok(master);
            }
            catch (ArgumentOutOfRangeException)
            {
                return BadRequest("Invalid id.");
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Discogs master request failed for id {Id}", id);
                return StatusCode(StatusCodes.Status502BadGateway, "Error while calling Discogs API.");
            }
        }
    }
}
