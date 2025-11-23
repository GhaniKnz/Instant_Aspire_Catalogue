namespace Aspire.WebApp.Services;

using System.Collections.Generic;
using Aspire.WebApp.Clients;

// petit service scoped pour garder filtres/cache/favs entre les pages
public sealed class GameStateService
{
    private readonly List<GameSummary> cache = [];
    private readonly Dictionary<int, GameSummary> cacheLookup = new();
    private readonly HashSet<int> favoriteIds = new();

    public GameFilter Filter { get; private set; } = new();

    public IReadOnlyList<GameSummary> CachedGames => cache;

    public IReadOnlyCollection<int> FavoriteIds => favoriteIds;

    public event Action? FavoritesChanged;

    public void UpdateFilter(GameFilter filter)
    {
        Filter = filter;
    }

    public void UpdateCache(IReadOnlyList<GameSummary> games)
    {
        cache.Clear();
        cacheLookup.Clear();
        foreach (var game in games)
        {
            cache.Add(game);
            cacheLookup[game.Id] = game;
        }
    }

    public void UpsertGame(GameSummary summary)
    {
        cacheLookup[summary.Id] = summary;

        var index = cache.FindIndex(game => game.Id == summary.Id);
        if (index >= 0)
        {
            cache[index] = summary;
        }
        else
        {
            cache.Add(summary);
        }
    }

    public bool TryGetCachedGame(int id, out GameSummary? summary)
    {
        if (cacheLookup.TryGetValue(id, out var cached))
        {
            summary = cached;
            return true;
        }

        summary = null;
        return false;
    }

    public bool IsFavorite(int id) => favoriteIds.Contains(id);

    public bool ToggleFavorite(int id)
    {
        bool isNowFavorite;
        if (!favoriteIds.Add(id))
        {
            favoriteIds.Remove(id);
            isNowFavorite = false;
        }
        else
        {
            isNowFavorite = true;
        }

        FavoritesChanged?.Invoke();
        return isNowFavorite;
    }
}
