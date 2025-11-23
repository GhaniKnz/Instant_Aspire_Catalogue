namespace Aspire.ApiService;

using Aspire.Persistence;
using global::Microsoft.AspNetCore.Authorization;
using global::Microsoft.AspNetCore.Mvc;
using global::Microsoft.EntityFrameworkCore;

public static class Endpoints
{
    private const string ReaderRoles = "lecteur,reader,user,gestionnaire,admin";
    private const string ManagerRoles = "admin,gestionnaire";

    public static void MapEndpoints(this WebApplication app)
    {
        MapTodoEndpoints(app);
        MapGameEndpoints(app);
    }

    private static void MapTodoEndpoints(WebApplication app)
    {
        app.MapGet(
            "/api/todo",
            [Authorize]
            async (MyAppContext db) => await db.TodoItems.ToListAsync()
        );

        app.MapPost(
            "/api/todo",
            [Authorize(Roles = ManagerRoles)]
            async ([FromBody] TodoItem item, [FromServices] MyAppContext db) =>
            {
                db.TodoItems.Add(item);
                await db.SaveChangesAsync();
                return Results.Created($"/api/todo/{item.Id}", item);
            }
        );
    }

    private static void MapGameEndpoints(WebApplication app)
    {
        var games = app.MapGroup("/api/games").WithTags("Games");

        games.MapGet(
                "/",
                [AllowAnonymous]
                async (
                    [AsParameters] GameQueryParameters parameters,
                    [FromServices] MyAppContext db,
                    CancellationToken cancellationToken
                ) =>
                {
                    var queryable = ApplyFilters(db.Games.AsNoTracking(), parameters);

                    var result = await queryable
                        .OrderByDescending(game => game.ReleaseDate)
                        .ThenBy(game => game.Title)
                        .Select(game => game.ToSummaryDto())
                        .ToListAsync(cancellationToken);

                    return Results.Ok(result);
                }
            )
            .WithName("GetGames");

        games.MapGet(
                "/{id:int}",
                [AllowAnonymous]
                async (int id, [FromServices] MyAppContext db, CancellationToken cancellationToken) =>
                {
                    var game = await db.Games
                        .AsNoTracking()
                        .Where(game => game.Id == id)
                        .Select(
                            game => game.ToDetailDto()
                        )
                        .FirstOrDefaultAsync(cancellationToken);

                    return game is null ? Results.NotFound() : Results.Ok(game);
                }
            )
            .WithName("GetGameById");

        games.MapPost(
                "/",
                [Authorize(Roles = ManagerRoles)]
                async (
                    [FromBody] CreateGameRequest request,
                    [FromServices] MyAppContext db,
                    CancellationToken cancellationToken
                ) =>
                {
                    var validationErrors = GameValidation.Validate(request);
                    if (validationErrors.Count > 0)
                    {
                        return Results.ValidationProblem(validationErrors);
                    }

                    var entity = new Game().Apply(request);
                    db.Games.Add(entity);
                    await db.SaveChangesAsync(cancellationToken);

                    return Results.Created($"/api/games/{entity.Id}", entity.ToDetailDto());
                }
            )
            .WithName("CreateGame");

        games.MapPut(
                "/{id:int}",
                [Authorize(Roles = ManagerRoles)]
                async (
                    int id,
                    [FromBody] UpdateGameRequest request,
                    [FromServices] MyAppContext db,
                    CancellationToken cancellationToken
                ) =>
                {
                    var validationErrors = GameValidation.Validate(request);
                    if (validationErrors.Count > 0)
                    {
                        return Results.ValidationProblem(validationErrors);
                    }

                    var entity = await db.Games.FindAsync(
                        new object?[] { id },
                        cancellationToken
                    );

                    if (entity is null)
                    {
                        return Results.NotFound();
                    }

                    entity.Apply(request);
                    await db.SaveChangesAsync(cancellationToken);

                    return Results.Ok(entity.ToDetailDto());
                }
            )
            .WithName("UpdateGame");

        games.MapDelete(
                "/{id:int}",
                [Authorize(Roles = ManagerRoles)]
                async (int id, [FromServices] MyAppContext db, CancellationToken cancellationToken) =>
                {
                    var entity = await db.Games.FindAsync(
                        new object?[] { id },
                        cancellationToken
                    );

                    if (entity is null)
                    {
                        return Results.NotFound();
                    }

                    db.Games.Remove(entity);
                    await db.SaveChangesAsync(cancellationToken);

                    return Results.NoContent();
                }
            )
            .WithName("DeleteGame");
    }

    private static IQueryable<Game> ApplyFilters(IQueryable<Game> query, GameQueryParameters parameters)
    {
        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            var pattern = $"%{parameters.Search.Trim()}%";
            query = query.Where(
                game =>
                    EF.Functions.Like(game.Title, pattern)
                    || EF.Functions.Like(game.Subtitle, pattern)
                    || EF.Functions.Like(game.DescriptionShort, pattern)
                    || EF.Functions.Like(game.Tags, pattern)
            );
        }

        if (!string.IsNullOrWhiteSpace(parameters.Platform))
        {
            var pattern = $"%{parameters.Platform.Trim()}%";
            query = query.Where(game => EF.Functions.Like(game.Platform, pattern));
        }

        if (!string.IsNullOrWhiteSpace(parameters.Genre))
        {
            var pattern = $"%{parameters.Genre.Trim()}%";
            query = query.Where(game => EF.Functions.Like(game.Genre, pattern));
        }

        if (!string.IsNullOrWhiteSpace(parameters.Publisher))
        {
            var pattern = $"%{parameters.Publisher.Trim()}%";
            query = query.Where(game => EF.Functions.Like(game.Publisher, pattern));
        }

        if (!string.IsNullOrWhiteSpace(parameters.Tags))
        {
            var tags = parameters.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var tag in tags)
            {
                var pattern = $"%{tag}%";
                query = query.Where(game => EF.Functions.Like(game.Tags, pattern));
            }
        }

        if (parameters.MinReleaseDate.HasValue)
        {
            query = query.Where(game => game.ReleaseDate >= parameters.MinReleaseDate);
        }

        if (parameters.MaxReleaseDate.HasValue)
        {
            query = query.Where(game => game.ReleaseDate <= parameters.MaxReleaseDate);
        }

        if (parameters.MinPrice.HasValue)
        {
            query = query.Where(game => game.Price >= parameters.MinPrice);
        }

        if (parameters.MaxPrice.HasValue)
        {
            query = query.Where(game => game.Price <= parameters.MaxPrice);
        }

        return query;
    }
}
