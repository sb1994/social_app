using Microsoft.AspNetCore.Mvc;
using Persistence;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/activities")]
public class ActivitesController(AppDBContext context) : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<List<Activity>>> GetActivities()
    {
        return await context.Activities.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Activity>> GetActivity(string id)
    {
        var activity = await context.Activities.FindAsync(id);

        if (activity == null) return NotFound();

        if (activity.Id != id) return BadRequest();

        Console.WriteLine("------------------------------");

        Console.WriteLine($"\n\nActivity details: {activity.Title}, {activity.Description}, {activity.Date}, \n\n");
        Console.WriteLine("------------------------------");

        return activity;
    }
}

