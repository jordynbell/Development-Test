using Domain.Data;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace Web.Controllers.Api
{
    [ApiController]
    [Route("api/groups")]
    public class GroupsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public GroupsApiController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public Task<List<Group>> GetAll() => _db.Groups.ToListAsync();

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Group>> GetById(int id) =>
            await _db.Groups.FindAsync(id) is { } g ? g : NotFound();

        [HttpPost]
        public async Task<ActionResult<Group>> Create(Group g)
        {
            _db.Groups.Add(g);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = g.Id }, g);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Group input)
        {
            var g = await _db.Groups.FindAsync(id);
            if (g is null) return NotFound();

            g.Name = input.Name;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var g = await _db.Groups.FindAsync(id);
            if (g is null) return NotFound();

            _db.Groups.Remove(g);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("{id:int}/users/count")]
        public Task<int> UsersCount(int id) =>
            _db.UserGroups.CountAsync(x => x.GroupId == id);

        [HttpGet("{id:int}/users")]
        public async Task<ActionResult<List<User>>> GetGroupUsers(int id)
        {
            var groupExists = await _db.Groups.AnyAsync(g => g.Id == id);
            if (!groupExists) return NotFound();

            var users = await _db.UserGroups
                .Where(ug => ug.GroupId == id)
                .Include(ug => ug.User)
                .Select(ug => ug.User)
                .ToListAsync();

            return users;
        }

        [HttpPost("{groupId:int}/users/{userId:int}")]
        public async Task<IActionResult> AddUserToGroup(int groupId, int userId)
        {
            var groupExists = await _db.Groups.AnyAsync(g => g.Id == groupId);
            var userExists = await _db.Users.AnyAsync(u => u.Id == userId);
            
            if (!groupExists || !userExists) return NotFound();

            var exists = await _db.UserGroups.FindAsync(userId, groupId);
            if (exists is null)
            {
                _db.UserGroups.Add(new UserGroup { UserId = userId, GroupId = groupId });
                await _db.SaveChangesAsync();
            }
            return NoContent();
        }

        [HttpDelete("{groupId:int}/users/{userId:int}")]
        public async Task<IActionResult> RemoveUserFromGroup(int groupId, int userId)
        {
            var link = await _db.UserGroups.FindAsync(userId, groupId);
            if (link is null) return NotFound();

            _db.UserGroups.Remove(link);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("{groupId:int}/permissions/{permissionId:int}")]
        public async Task<IActionResult> AddPermission(int groupId, int permissionId)
        {
            var groupExists = await _db.Groups.AnyAsync(g => g.Id == groupId);
            var permExists = await _db.Permissions.AnyAsync(p => p.Id == permissionId);
            if (!groupExists || !permExists) return NotFound();

            var link = await _db.GroupPermissions.FindAsync(groupId, permissionId);
            if (link is null)
            {
                _db.GroupPermissions.Add(new GroupPermission { GroupId = groupId, PermissionId = permissionId });
                await _db.SaveChangesAsync();
            }
            return NoContent();
        }

        [HttpDelete("{groupId:int}/permissions/{permissionId:int}")]
        public async Task<IActionResult> RemovePermission(int groupId, int permissionId)
        {
            var link = await _db.GroupPermissions.FindAsync(groupId, permissionId);
            if (link is null) return NotFound();

            _db.GroupPermissions.Remove(link);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}