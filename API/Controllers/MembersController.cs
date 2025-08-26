using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")] // localhost:5001/api/members
    [ApiController]
    public class MembersController(AppDbContext context) : ControllerBase
    {
        [HttpGet]
        public  async Task<ActionResult<IReadOnlyList<AppUser>>> GetMemebers()
        {
            var memebers = await context.Users.ToListAsync();

            return memebers;
        }

        [HttpGet("{id}")] // localhost:5001/api/members/bob-id
        public async Task<ActionResult<AppUser>> GetMember(string id)
        {
            var memeber = await context.Users.FindAsync(id);

            if (memeber == null) return NotFound();

            return memeber;
        }
    }
}
