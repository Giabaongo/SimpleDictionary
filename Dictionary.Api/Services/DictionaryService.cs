using System.Text.Json;
using Dictionary.Api.Data;
using Dictionary.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Dictionary.Api.Services;

public class DictionaryService
{
    private readonly DictionaryDbContext _context;
    private readonly HttpClient _httpClient;
    private readonly ILogger<DictionaryService> _logger;

    public DictionaryService(DictionaryDbContext context, HttpClient httpClient, ILogger<DictionaryService> logger)
    {
        _context = context;
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<Word?> GetWordAsync(string wordText)
    {
        // Normalize input
        wordText = wordText.Trim().ToLowerInvariant();

        // 1. Check cache (DB)
        var cachedWord = await _context.Words
            .FirstOrDefaultAsync(w => w.WordText == wordText);

        if (cachedWord != null)
        {
            _logger.LogInformation("Word '{Word}' found in cache", wordText);
            return cachedWord;
        }

        // 2. Call external API
        _logger.LogInformation("Word '{Word}' not in cache, calling external API", wordText);
        var externalWord = await FetchFromExternalApiAsync(wordText);

        if (externalWord == null)
        {
            return null;
        }

        // 3. Save to cache
        _context.Words.Add(externalWord);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Word '{Word}' saved to cache", wordText);

        return externalWord;
    }

    public async Task<List<Word>> GetAllCachedWordsAsync()
    {
        return await _context.Words
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync();
    }

    private async Task<Word?> FetchFromExternalApiAsync(string wordText)
    {
        try
        {
            var response = await _httpClient.GetAsync(
                $"https://api.dictionaryapi.dev/api/v2/entries/en/{Uri.EscapeDataString(wordText)}");

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("External API returned {StatusCode} for word '{Word}'", 
                    response.StatusCode, wordText);
                return null;
            }

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // API returns an array, get first entry
            if (root.GetArrayLength() == 0)
            {
                return null;
            }

            var entry = root[0];

            // Extract phonetic
            string? phonetic = null;
            if (entry.TryGetProperty("phonetic", out var phoneticElement))
            {
                phonetic = phoneticElement.GetString();
            }

            // Extract first definition from first meaning
            string? meaning = null;
            if (entry.TryGetProperty("meanings", out var meanings) && meanings.GetArrayLength() > 0)
            {
                var firstMeaning = meanings[0];
                if (firstMeaning.TryGetProperty("definitions", out var definitions) && definitions.GetArrayLength() > 0)
                {
                    var firstDef = definitions[0];
                    if (firstDef.TryGetProperty("definition", out var defElement))
                    {
                        meaning = defElement.GetString();
                    }
                }
            }

            if (string.IsNullOrEmpty(meaning))
            {
                _logger.LogWarning("Could not extract definition for word '{Word}'", wordText);
                return null;
            }

            return new Word
            {
                WordText = wordText,
                Phonetic = phonetic,
                Meaning = meaning,
                CreatedAt = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching word '{Word}' from external API", wordText);
            return null;
        }
    }
}
