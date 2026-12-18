using FitTrackLite.API.Data;
using FitTrackLite.API.DTOs;
using FitTrackLite.API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitTrackLite.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkoutsController(AppDbContext context) : ControllerBase
{
    // GET: api/workouts
    [HttpGet]
    public async Task<ActionResult<IEnumerable<WorkoutResponseDto>>> GetAll()
    {
        var workouts = await context.Workouts
            .Select(w => new WorkoutResponseDto
            {
                Id = w.Id,
                Title = w.Title,
                Date = w.Date,
                DurationMinutes = w.DurationMinutes,
                Notes = w.Notes
            })
            .ToListAsync();

        return Ok(workouts);
    }

    // GET: api/workouts/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkoutResponseDto>> GetById(int id)
    {
        var workout = await context.Workouts.FindAsync(id);

        if (workout is null)
            return NotFound();

        return Ok(ToResponse(workout));
    }

    // POST: api/workouts
    [HttpPost]
    public async Task<ActionResult<WorkoutResponseDto>> Create(
        WorkoutCreateDto dto)
    {
        var workout = new Workout
        {
            Title = dto.Title,
            Date = dto.Date!.Value,
            DurationMinutes = dto.DurationMinutes,
            Notes = dto.Notes
        };

        context.Workouts.Add(workout);
        await context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = workout.Id },
            ToResponse(workout));
    }

    // PUT: api/workouts/1
    [HttpPut("{id:int}")]
    public async Task<ActionResult<WorkoutResponseDto>> Update(
        int id,
        WorkoutCreateDto dto)
    {
        var workout = await context.Workouts.FindAsync(id);

        if (workout is null)
            return NotFound();

        workout.Title = dto.Title;
        workout.Date = dto.Date!.Value;
        workout.DurationMinutes = dto.DurationMinutes;
        workout.Notes = dto.Notes;

        await context.SaveChangesAsync();

        return Ok(ToResponse(workout));
    }

    // DELETE: api/workouts/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var workout = await context.Workouts.FindAsync(id);

        if (workout is null)
            return NotFound();

        context.Workouts.Remove(workout);
        await context.SaveChangesAsync();

        return NoContent();
    }

    private static WorkoutResponseDto ToResponse(Workout workout)
    {
        return new WorkoutResponseDto
        {
            Id = workout.Id,
            Title = workout.Title,
            Date = workout.Date,
            DurationMinutes = workout.DurationMinutes,
            Notes = workout.Notes
        };
    }
}
