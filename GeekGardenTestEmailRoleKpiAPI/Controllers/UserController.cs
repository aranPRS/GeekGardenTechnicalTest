using GeekGardenTestEmailRoleKpiAPI.Data;
using GeekGardenTestEmailRoleKpiAPI.Model;
using GeekGardenTestEmailRoleKpiAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace GeekGardenTestEmailRoleKpiAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetUsers()
        {
            var email = HttpContext.Items["UserEmail"]?.ToString();
            if (string.IsNullOrEmpty(email))
                return BadRequest("Email header missing.");

            var currentUser = _context.Users.FirstOrDefault(u => u.Email == email);
            if (currentUser == null)
                return Unauthorized("User not found.");

            IQueryable<UserModel> query = _context.Users;

            switch (currentUser.Role)
            {
                case "ADM": 
                    break;

                case "MNG": 
                    query = query.Where(u => u.Department == currentUser.Department);
                    break;

                case "EMP": 
                    query = query.Where(u => u.Email == currentUser.Email);
                    break;

                default:
                    return Unauthorized("Invalid role");
            }

            var result = query.ToList();
            return Ok(result);
        }
    }
}
