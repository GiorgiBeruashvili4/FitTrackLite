using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace FitTrackLite.Tests;

public class WorkoutsControllerTests : IClassFixture<FitTrackApiFactory>
{
    private readonly HttpClient _client;

    public WorkoutsControllerTests(FitTrackApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    // 1. Health endpoint returns 200 OK.
    [Fact]
    public async Task Health_ReturnsHealthy()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal("Healthy", body.GetProperty("status").GetString());
    }

    // 2. GET all workouts returns an array.
    [Fact]
    public async Task GetAll_ReturnsWorkoutList()
    {
        var response = await _client.GetAsync("/api/workouts");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(JsonValueKind.Array, body.ValueKind);
    }

    // 3. POST creates a new workout.
    [Fact]
    public async Task Create_ValidWorkout_ReturnsCreated()
    {
        var workout = new
        {
            Title = "Chest Day",
            Date = DateTime.UtcNow,
            DurationMinutes = 60,
            Notes = "Bench press and dumbbell exercises"
        };

        var response = await _client.PostAsJsonAsync(
            "/api/workouts", workout);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.True(body.GetProperty("id").GetInt32() > 0);
        Assert.Equal(
            "Chest Day",
            body.GetProperty("title").GetString());
    }

    // 4. POST with invalid data returns 400.
    [Fact]
    public async Task Create_InvalidWorkout_ReturnsBadRequest()
    {
        var workout = new
        {
            Date = DateTime.UtcNow,
            DurationMinutes = 60
        };

        var response = await _client.PostAsJsonAsync(
            "/api/workouts", workout);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    // 5. GET unknown workout returns 404.
    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFound()
    {
        var response = await _client.GetAsync(
            "/api/workouts/999999");

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    // 6. PUT updates an existing workout.
    [Fact]
    public async Task Update_ExistingWorkout_ReturnsOk()
    {
        var workout = new
        {
            Title = "Leg Day",
            Date = DateTime.UtcNow,
            DurationMinutes = 45,
            Notes = "Squats"
        };

        var createResponse = await _client.PostAsJsonAsync(
            "/api/workouts", workout);

        var created = await createResponse.Content
            .ReadFromJsonAsync<JsonElement>();

        var id = created.GetProperty("id").GetInt32();

        var updatedWorkout = new
        {
            Title = "Updated Leg Day",
            Date = DateTime.UtcNow,
            DurationMinutes = 75,
            Notes = "Squats and lunges"
        };

        var response = await _client.PutAsJsonAsync(
            $"/api/workouts/{id}", updatedWorkout);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // 7. DELETE removes an existing workout.
    [Fact]
    public async Task Delete_ExistingWorkout_ReturnsNoContent()
    {
        var workout = new
        {
            Title = "Back Day",
            Date = DateTime.UtcNow,
            DurationMinutes = 50,
            Notes = "Pull-ups"
        };

        var createResponse = await _client.PostAsJsonAsync(
            "/api/workouts", workout);

        var created = await createResponse.Content
            .ReadFromJsonAsync<JsonElement>();

        var id = created.GetProperty("id").GetInt32();

        var response = await _client.DeleteAsync(
            $"/api/workouts/{id}");

        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);
    }

    // 8. PUT with unknown id returns 404.
    [Fact]
    public async Task Update_UnknownId_ReturnsNotFound()
    {
        var workout = new
        {
            Title = "Ghost Workout",
            Date = DateTime.UtcNow,
            DurationMinutes = 30
        };

        var response = await _client.PutAsJsonAsync(
            "/api/workouts/999999", workout);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // 9. DELETE with unknown id returns 404.
    [Fact]
    public async Task Delete_UnknownId_ReturnsNotFound()
    {
        var response = await _client.DeleteAsync("/api/workouts/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
