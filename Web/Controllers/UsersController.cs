using System.Net.Http.Json;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

public class UsersController : Controller
{
    private readonly HttpClient _api;
    public UsersController(IHttpClientFactory factory) =>
        _api = factory.CreateClient("Api");

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var users = await _api.GetFromJsonAsync<List<User>>("/api/users");
        return View(users);
    }

    public IActionResult Create() => View(new User());

    [HttpPost]
    public async Task<IActionResult> Create(User u)
    {
        if (!ModelState.IsValid) return View(u);
        var resp = await _api.PostAsJsonAsync("/api/users", u);
        if (!resp.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Create failed");
            return View(u);
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var u = await _api.GetFromJsonAsync<User>($"/api/users/{id}");
        return u is null ? NotFound() : View(u);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(User u)
    {
        if (!ModelState.IsValid) return View(u);
        var resp = await _api.PutAsJsonAsync($"/api/users/{u.Id}", u);
        if (!resp.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Update failed");
            return View(u);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _api.DeleteAsync($"/api/users/{id}");
        return RedirectToAction(nameof(Index));
    }
}