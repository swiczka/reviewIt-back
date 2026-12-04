using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using user_microservice.Data;
using user_microservice.Dtos;
using user_microservice.Models;

namespace user_microservice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = UserRoles.Admin)]
    public class AdminController : ControllerBase
    {
        private static readonly HashSet<string> AssignableRoles = new(StringComparer.Ordinal)
        {
            UserRoles.User,
            UserRoles.Moderator,
            UserRoles.Admin
        };

        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpGet("users")]
        public async Task<ActionResult<IReadOnlyList<UserListItemDto>>> GetUsers()
        {
            var users = _userManager.Users.ToList();
            var list = new List<UserListItemDto>(users.Count);

            // shortcut: GetRolesAsync na każdego użytkownika, OK dla małej listy; przy tysiącach kont - join z UserRoles
            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                list.Add(new UserListItemDto
                {
                    Id = u.Id,
                    Email = u.Email ?? string.Empty,
                    Username = u.UserName ?? string.Empty,
                    Roles = roles.OrderBy(r => r).ToList(),
                    IsBanned = u.IsBanned
                });
            }

            return Ok(list);
        }

        [HttpPost("users/{userId}/roles")]
        public async Task<ActionResult> AssignRole(string userId, [FromBody] AssignRoleDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RoleName) || !AssignableRoles.Contains(dto.RoleName))
            {
                return BadRequest("Invalid role. Allowed: User, Moderator, Admin.");
            }

            if (!await _roleManager.RoleExistsAsync(dto.RoleName))
            {
                return BadRequest("Role does not exist.");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound("User not found.");
            }

            if (await _userManager.IsInRoleAsync(user, dto.RoleName))
            {
                return Ok("User already has this role.");
            }

            if (dto.RoleName == UserRoles.Admin)
            {
                return StatusCode(StatusCodes.Status403Forbidden,
                    "Admin role cannot be assigned from this panel.");
            }

            var add = await _userManager.AddToRoleAsync(user, dto.RoleName);
            if (!add.Succeeded)
            {
                return BadRequest(string.Join(" ", add.Errors.Select(e => e.Description)));
            }

            if (dto.RoleName == UserRoles.Moderator)
            {
                var current = await _userManager.GetRolesAsync(user);
                if (!current.Contains(UserRoles.Admin) && !current.Contains(UserRoles.User))
                {
                    await _userManager.AddToRoleAsync(user, UserRoles.User);
                }
            }

            return NoContent();
        }

        [HttpDelete("users/{userId}/roles/{roleName}")]
        public async Task<ActionResult> RemoveRole(string userId, string roleName)
        {
            if (!AssignableRoles.Contains(roleName))
            {
                return BadRequest("Invalid role.");
            }

            var callerId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                           ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (callerId == userId && roleName == UserRoles.Admin)
            {
                return BadRequest("You cannot remove your own Admin role.");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound("User not found.");
            }

            if (!await _userManager.IsInRoleAsync(user, roleName))
            {
                return Ok("User does not have this role.");
            }

            var admins = await _userManager.GetUsersInRoleAsync(UserRoles.Admin);
            if (roleName == UserRoles.Admin && admins.Count == 1 && admins.Any(u => u.Id == userId))
            {
                return BadRequest("Cannot remove the last administrator.");
            }

            var remove = await _userManager.RemoveFromRoleAsync(user, roleName);
            if (!remove.Succeeded)
            {
                return BadRequest(string.Join(" ", remove.Errors.Select(e => e.Description)));
            }

            return NoContent();
        }
    }
}
