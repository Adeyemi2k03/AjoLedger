using System.Text.Json.Serialization;
using AjoLedger.Domain;
using AjoLedger.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var password = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD")
    ?? throw new InvalidOperationException("POSTGRES_PASSWORD is not set");

builder.Services.AddDbContext<AjoLedgerDbContext>(options => options.UseNpgsql(
    $"Host=127.0.0.1;Port=5434;Database=ajoledger;Username=ajoledger;Password={password}"));

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(null, allowIntegerValues: false)));

var app = builder.Build();

app.MapPost("/api/v1/groups", async (CreateGroupRequest request, AjoLedgerDbContext db) =>
{
    Group group;
    try
    {
        group = new Group(request.OrganizerId, request.Name, new Money(request.ContributionKobo, "NGN"),
            request.Frequency, request.PayoutOrder, request.Size);
    }
    catch (ArgumentException ex)
    {
        return Results.Problem(ex.Message, statusCode: 400);
    }

    db.Groups.Add(group);
    await db.SaveChangesAsync();

    return Results.Created($"/api/v1/groups/{group.Id}", new { group.Id, group.InviteCode });
});

app.MapPost("/api/v1/groups/join", async (JoinGroupRequest request, AjoLedgerDbContext db) =>
{
    var code = request.InviteCode?.Trim().ToUpperInvariant() ?? "";
    var group = await db.Groups.SingleOrDefaultAsync(g => g.InviteCode == code);

    if (group is null)
    {
        return Results.Problem("No group has that invite code", statusCode: 404);
    }

    var result = group.Join(request.UserId, code);
    if (!result.IsSuccess)
    {
        return Results.Problem(result.Error, statusCode: 409);
    }

    await db.SaveChangesAsync();
    return Results.Ok(new { group.Id, group.Name, Members = group.Members.Count });
});

app.Run();

record CreateGroupRequest(Guid OrganizerId, string Name, long ContributionKobo, Frequency Frequency, PayoutOrder PayoutOrder, int Size);

record JoinGroupRequest(Guid UserId, string InviteCode);