using CollabSpaceAI.Application.DTOs.Auth;
using CollabSpaceAI.Application.DTOs.Users;
using CollabSpaceAI.Application.Interfaces.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace CollabSpaceAI.API.Controllers
{
    [Route("api/admin/users")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    [EnableRateLimiting("FixedPolicy")]
    public class AdminUserController : ControllerBase
    {
        private readonly IAdminUserService adminUserService;
        public AdminUserController(IAdminUserService _adminUserService)
        {
            adminUserService = _adminUserService;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // GET api/admin/users
        [HttpGet]
        public async Task<ActionResult<List<UserListItemDto>>> GetAll(string? search, int page = 1, int pageSize = 10)
        {
            var result = await adminUserService.GetUsersAsync(search, page, pageSize);

            return Ok(new
            {
                result.Users,
                result.TotalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        // GET api/admin/users/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDetailsDto>> GetById(string id)
        {
            var user = await adminUserService.GetUserByIdAsync(id);

            if (user == null)
                return NotFound(new { message = "User not found." });

            return Ok(user);
        }

        // POST api/admin/users
        [HttpPost]
        public async Task<IActionResult> Create(CreateUserDto dto)
        {
            var (succeeded, errors) = await adminUserService.CreateUserAsync(dto, CurrentUserId);

            if (!succeeded)
                return BadRequest(new { message = "User creation failed.", errors });

            return Ok(new { message = "User created successfully." });
        }

        // PUT api/admin/users/{id}/role
        [HttpPut("{id}/role")]
        public async Task<IActionResult> ChangeRole(string id, ChangeRoleDto dto)
        {
            if (id == CurrentUserId)
                return BadRequest(new { message = "You cannot change your own role." });

            var succeeded = await adminUserService.ChangeRoleAsync(id, dto.Role);

            if (!succeeded)
                return NotFound(new { message = "User not found." });

            return Ok(new { message = "Role updated successfully." });
        }

        // PATCH api/admin/users/{id}/block
        [HttpPatch("{id}/block")]
        public async Task<IActionResult> Block(string id)
        {
            if (id == CurrentUserId)
                return BadRequest(new { message = "You cannot block your own account." });

            var succeeded = await adminUserService.SetActiveAsync(id, false);

            if (!succeeded)
                return NotFound(new { message = "User not found." });

            return Ok(new { message = "User blocked successfully." });
        }

        // PATCH api/admin/users/{id}/unblock
        [HttpPatch("{id}/unblock")]
        public async Task<IActionResult> Unblock(string id)
        {
            var succeeded = await adminUserService.SetActiveAsync(id, true);

            if (!succeeded)
                return NotFound(new { message = "User not found." });

            return Ok(new { message = "User unblocked successfully." });
        }

        // DELETE api/admin/users/{id}  (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (id == CurrentUserId)
                return BadRequest(new { message = "You cannot delete your own account." });

            var succeeded = await adminUserService.DeleteUserAsync(id, CurrentUserId);

            if (!succeeded)
                return NotFound(new { message = "User not found." });

            return Ok(new { message = "User deleted successfully." });
        }
    }
}