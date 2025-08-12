using Domain.Data;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Web.Controllers.Api
{
    [ApiController]
    [Route("api/users")]
    public class UsersApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public UsersApiController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public Task<List<User>> GetAll() => _db.Users.ToListAsync();

        [HttpGet("{id:int}")]
        public async Task<ActionResult<User>> GetById(int id) =>
            await _db.Users.FindAsync(id) is { } u ? u : NotFound();

        [HttpPost]
        public async Task<ActionResult<User>> Create(User u)
        {
            _db.Users.Add(u);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = u.Id }, u);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, User input)
        {
            var u = await _db.Users.FindAsync(id);
            if (u is null) return NotFound();

            u.Name = input.Name;
            u.Surname = input.Surname;
            u.Email = input.Email;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var u = await _db.Users.FindAsync(id);
            if (u is null) return NotFound();

            _db.Users.Remove(u);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("count")]
        public Task<int> Count() => _db.Users.CountAsync();

        [HttpPost("{userId:int}/groups/{groupId:int}")]
        public async Task<IActionResult> AddToGroup(int userId, int groupId)
        {
            var userExists = await _db.Users.AnyAsync(u => u.Id == userId);
            var groupExists = await _db.Groups.AnyAsync(g => g.Id == groupId);
            
            if (!userExists || !groupExists) 
                return NotFound($"User {userId} or Group {groupId} not found");

            var exists = await _db.UserGroups.FindAsync(userId, groupId);
            if (exists is not null)
                return Conflict("User is already in this group");

            var userGroup = new UserGroup 
            { 
                UserId = userId, 
                GroupId = groupId 
            };
            
            _db.UserGroups.Add(userGroup);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{userId:int}/groups/{groupId:int}")]
        public async Task<IActionResult> RemoveFromGroup(int userId, int groupId)
        {
            var link = await _db.UserGroups.FindAsync(userId, groupId);
            if (link is null) return NotFound();

            _db.UserGroups.Remove(link);
            await _db.SaveChangesAsync();
            return NoContent();
        }
        
        [HttpGet("{userId:int}/groups")]
        public async Task<ActionResult<List<Group>>> GetGroupsForUser(int userId)
        {
            var exists = await _db.Users.AnyAsync(u => u.Id == userId);
            if (!exists) return NotFound();

            var groups = await _db.UserGroups
                .Where(ug => ug.UserId == userId)
                .Select(ug => ug.Group)
                .AsNoTracking()
                .ToListAsync();

            return groups;
        }

    }
}