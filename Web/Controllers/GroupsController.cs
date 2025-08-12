using System.Net.Http.Json;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    public class GroupsController : Controller
    {
        private readonly HttpClient _api;
        public GroupsController(IHttpClientFactory factory) =>
            _api = factory.CreateClient("Api");

        public async Task<IActionResult> Index()
        {
            var groups = await _api.GetFromJsonAsync<List<Group>>("/api/groups");
            return View(groups ?? new List<Group>());
        }

        public IActionResult Create() => View(new Group());

        [HttpPost]
        public async Task<IActionResult> Create(Group g)
        {
            if (!ModelState.IsValid) return View(g);
            
            var resp = await _api.PostAsJsonAsync("/api/groups", g);
            if (!resp.IsSuccessStatusCode) 
            { 
                ModelState.AddModelError("", "Create failed"); 
                return View(g); 
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var g = await _api.GetFromJsonAsync<Group>($"/api/groups/{id}");
            return g is null ? NotFound() : View(g);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Group g)
        {
            if (!ModelState.IsValid) return View(g);
            
            var resp = await _api.PutAsJsonAsync($"/api/groups/{g.Id}", g);
            if (!resp.IsSuccessStatusCode) 
            { 
                ModelState.AddModelError("", "Update failed"); 
                return View(g); 
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _api.DeleteAsync($"/api/groups/{id}");
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Manage(int id)
        {
            var group = await _api.GetFromJsonAsync<Group>($"/api/groups/{id}");
            if (group is null) return NotFound();

            var users = await _api.GetFromJsonAsync<List<User>>($"/api/groups/{id}/users");
            var allUsers = await _api.GetFromJsonAsync<List<User>>("/api/users");
            
            var usersInGroup = users?.Select(u => u.Id).ToHashSet() ?? new HashSet<int>();
            var availableUsers = allUsers?.Where(u => !usersInGroup.Contains(u.Id)).ToList() ?? new List<User>();
            
            ViewBag.Users = users ?? new List<User>();
            ViewBag.AvailableUsers = availableUsers;
            return View(group);
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(int groupId, int userId)
        {
            var resp = await _api.PostAsync($"/api/groups/{groupId}/users/{userId}", null);
            if (!resp.IsSuccessStatusCode)
            {
                TempData["Error"] = "Failed to add user to group. Please check if the user exists.";
            }
            return RedirectToAction(nameof(Manage), new { id = groupId });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveUser(int groupId, int userId)
        {
            var resp = await _api.DeleteAsync($"/api/groups/{groupId}/users/{userId}");
            if (!resp.IsSuccessStatusCode)
            {
                TempData["Error"] = "Failed to remove user from group.";
            }
            return RedirectToAction(nameof(Manage), new { id = groupId });
        }
    }
}
