using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using review_microservice.Dtos;
using review_microservice.Interfaces;
using review_microservice.Models;

using review_microservice;

namespace review_microservice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewRepository _reviewRepository;

        public ReviewController(IReviewRepository repository)
        {
            _reviewRepository = repository;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyCollection<ReviewReadDto>>> Index()
        {
            var reviews = await _reviewRepository.GetAllAsync();

            var reviewDtos = reviews.Select(review => new ReviewReadDto
            {
                AlbumId = review.AlbumId,
                AppUserId = review.AppUserId,
                Content = review.Content,
                CreatedAt = review.CreatedAt,
                Id = review.Id,
                Title = review.Title,
                Value = review.Value
            });

            return Ok(reviewDtos);
        }

        [AllowAnonymous]
        [HttpGet("{id}", Name = "GetReviewById")]
        public async Task<ActionResult<ReviewReadDto>> GetReviewById(int id)
        {
            var review = await _reviewRepository.GetByIdAsync(id);

            if (review != null)
            {
                var reviewDto = new ReviewReadDto
                {
                    AlbumId = review.AlbumId,
                    AppUserId = review.AppUserId,
                    Content = review.Content,
                    CreatedAt = review.CreatedAt,
                    Id = review.Id,
                    Title = review.Title,
                    Value = review.Value
                };
                return Ok(reviewDto);
            }
            else return NotFound();
        }

        [HttpPost]
        [Authorize(Policy = "NotBannedPolicy")]
        public async Task<ActionResult<ReviewReadDto>> CreateReview([FromBody] ReviewCreateDto dto)
        {
            var callerId = JwtUserClaims.GetUserId(User);
            if (callerId == null)
            {
                return Forbid();
            }

            var existing = await _reviewRepository.GetByUserAndAlbumAsync(callerId, dto.AlbumId);
            if (existing != null)
            {
                return DuplicateReviewResult(existing, dto);
            }

            var review = new Review()
            {
                Title = dto.Title,
                Value = dto.Value,
                AlbumId = dto.AlbumId,
                Content = dto.Content,
                CreatedAt = DateTime.UtcNow,
                AppUserId = callerId
            };

            var success = await _reviewRepository.AddAsync(review);

            if (success)
            {
                var reviewRead = new ReviewReadDto()
                {
                    AlbumId = review.AlbumId,
                    AppUserId = review.AppUserId,
                    Content = review.Content,
                    CreatedAt = review.CreatedAt,
                    Id = review.Id,
                    Title = review.Title,
                    Value = review.Value
                };
                return CreatedAtRoute(nameof(GetReviewById), new { id = reviewRead.Id }, reviewRead);
            }

            // Zapis odrzucony przez indeks unikalny: równoległe zapytanie zapisało recenzję chwilę wcześniej
            existing = await _reviewRepository.GetByUserAndAlbumAsync(callerId, dto.AlbumId);
            if (existing != null)
            {
                return DuplicateReviewResult(existing, dto);
            }

            return BadRequest();
        }

        // Ten sam payload (np. podwójne kliknięcie) -> 200 z istniejącą recenzją; inna treść -> 409
        private ActionResult<ReviewReadDto> DuplicateReviewResult(Review existing, ReviewCreateDto dto)
        {
            bool samePayload = existing.Value == dto.Value
                && (existing.Title ?? string.Empty) == (dto.Title ?? string.Empty)
                && (existing.Content ?? string.Empty) == (dto.Content ?? string.Empty);

            if (!samePayload)
            {
                return Conflict("You have already submitted a different review for this album.");
            }

            return Ok(new ReviewReadDto
            {
                AlbumId = existing.AlbumId,
                AppUserId = existing.AppUserId,
                Content = existing.Content,
                CreatedAt = existing.CreatedAt,
                Id = existing.Id,
                Title = existing.Title,
                Value = existing.Value
            });
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "NotBannedPolicy")]
        public async Task<ActionResult> UpdateReview(int id, [FromBody] ReviewUpdateDto dto)
        {
            var review = await _reviewRepository.GetByIdAsync(id);
            if (review == null)
            {
                return NotFound($"Review with id {id} not found.");
            }

            var callerId = JwtUserClaims.GetUserId(User);
            if (review.AppUserId != callerId)
            {
                return Forbid();
            }

            //co jak użytkownik usunie treść i tytuł, ale zostawi ocenę?
            //mogą być komentarze więc nie można zaaktaulizować w ten sposób
            bool isRatingOnly = String.IsNullOrWhiteSpace(review.Title) && String.IsNullOrWhiteSpace(review.Content);
            bool updateHasEmptyContent = String.IsNullOrWhiteSpace(dto.Title) || String.IsNullOrWhiteSpace(dto.Content);
            if(isRatingOnly && updateHasEmptyContent)
            {
                review.Value = dto.Value;
            }
            else if (!isRatingOnly && updateHasEmptyContent)
            {
                return BadRequest("Cannot update review with empty title and content. " +
                      "If you want to update only the rating, please provide the existing title and content.");
            }
            else
            {
                review.Title = dto.Title;
                review.Value = dto.Value;
                review.Content = dto.Content;
            }

            var success = await _reviewRepository.UpdateAsync(review);
            if (success)
            {
                return NoContent();
            }
            else return BadRequest($"Unable to update review with id {id}");
        }
    }
}