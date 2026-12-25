using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using BookingApp.DAL.Context;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace BookingApp.Tests;

public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _db =
        new PostgreSqlBuilder("docker.io/library/postgres:18-alpine").Build();
    public async Task InitializeAsync()
    {
        await _db.StartAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(_db.GetConnectionString()).Options;
        await using var context = new ApplicationDbContext(options);
        await context.Database.MigrateAsync(); // before startup seeding runs
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Default", _db.GetConnectionString());
        builder.UseSetting("Jwt:Key", "test-only-signing-key-at-least-32-characters");
        builder.UseSetting("Admin:Email", "admin@test.local");
        builder.UseSetting("Admin:Password", "Passw0rd!");
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _db.DisposeAsync();
    }
}

public class BookingApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private record Token(string token);
    private record Created(int Id);

    private HttpClient NewClient() => factory.CreateClient(
        new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

    private async Task<HttpClient> LoginAsync(string email)
    {
        var client = NewClient();
        var response = await client.PostAsJsonAsync("/api/auth/login",
            new { email, password = "Passw0rd!" });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<Token>();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", body!.token);
        return client;
    }

    private async Task<HttpClient> NewUserAsync()
    {
        var name = "u" + Guid.NewGuid().ToString("N");
        var response = await NewClient().PostAsJsonAsync("/api/auth/register",
            new { username = name, email = $"{name}@test.local", password = "Passw0rd!" });
        response.EnsureSuccessStatusCode();
        return await LoginAsync($"{name}@test.local");
    }

    private async Task<int> NewSlotAsync()
    {
        var admin = await LoginAsync("admin@test.local");

        var resource = await admin.PostAsJsonAsync("/api/resources", new { name = "Room" });
        if (!resource.IsSuccessStatusCode)
            throw new Exception(
                $"DEBUG {(int)resource.StatusCode} | {resource.RequestMessage!.RequestUri} | " +
                $"header sent: {resource.RequestMessage.Headers.Authorization is not null} | " +
                $"{resource.Headers.WwwAuthenticate}");
        var resourceId = (await resource.Content.ReadFromJsonAsync<Created>())!.Id;

        var start = DateTime.UtcNow.AddDays(1);
        var slot = await admin.PostAsJsonAsync("/api/timeslots",
            new { resourceId, startsAt = start, endsAt = start.AddHours(1) });
        slot.EnsureSuccessStatusCode();
        return (await slot.Content.ReadFromJsonAsync<Created>())!.Id;
    }

    [Fact]
    public async Task SimultaneousBookings_OnlyOneSucceeds()
    {
        var timeSlotId = await NewSlotAsync();
        var first = await NewUserAsync();
        var second = await NewUserAsync();

        var responses = await Task.WhenAll(
            first.PostAsJsonAsync("/api/bookings", new { timeSlotId }),
            second.PostAsJsonAsync("/api/bookings", new { timeSlotId }));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task CancellingAnotherUsersBooking_ReturnsNotFound()
    {
        var timeSlotId = await NewSlotAsync();
        var owner = await NewUserAsync();
        var other = await NewUserAsync();

        var response = await owner.PostAsJsonAsync("/api/bookings", new { timeSlotId });
        response.EnsureSuccessStatusCode();
        var booking = await response.Content.ReadFromJsonAsync<Created>();

        var cancel = await other.PostAsync($"/api/bookings/{booking!.Id}/cancel", null);

        Assert.Equal(HttpStatusCode.NotFound, cancel.StatusCode);
    }
}