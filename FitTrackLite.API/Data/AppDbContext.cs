using FitTrackLite.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace FitTrackLite.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Workout> Workouts => Set<Workout>();
}
