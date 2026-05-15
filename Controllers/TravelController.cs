using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelProject.Data;
using TravelProject.Models;

namespace TravelProject.Controllers;

[Authorize]
public class TravelController : Controller
{
    private static readonly HashSet<string> AllowedTransport = new(StringComparer.OrdinalIgnoreCase)
    {
        "air", "rail", "car", "mixed"
    };

    private readonly ApplicationDbContext _dbContext;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<TravelController> _logger;

    public TravelController(
        ApplicationDbContext dbContext,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<TravelController> logger)
    {
        _dbContext = dbContext;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Archive()
    {
        return View();
    }

    [HttpGet]
    public IActionResult AdminTours()
    {
        return View();
    }

    [HttpGet("/api/travel/history")]
    public async Task<IActionResult> GetMyHistory()
    {
        var userId = TryGetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var history = await _dbContext.TravelHistoryEntries
            .AsNoTracking()
            .Where(entry => entry.UserAccountId == userId.Value)
            .OrderByDescending(entry => entry.VisitedAt)
            .Take(200)
            .Select(entry => new
            {
                entry.Id,
                entry.PlaceName,
                entry.Country,
                entry.City,
                entry.TransportType,
                entry.RouteMode,
                entry.Budget,
                entry.DurationHours,
                entry.StartLatitude,
                entry.StartLongitude,
                entry.VisitedAt,
                entry.Notes
            })
            .ToListAsync();

        return Ok(history);
    }

    [HttpPost("/api/travel/history")]
    public async Task<IActionResult> AddHistoryEntry([FromBody] CreateHistoryEntryRequest request)
    {
        var userId = TryGetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var placeName = Clean(request.PlaceName, string.Empty, 140);
        if (string.IsNullOrWhiteSpace(placeName))
        {
            return BadRequest(new { error = "Орын атауын енгізіңіз." });
        }

        var transport = NormalizeTransport(request.TransportType);
        var routeMode = Clean(request.RouteMode, "direct", 24).ToLowerInvariant();
        if (routeMode is not ("direct" or "scenic" or "custom"))
        {
            routeMode = "direct";
        }

        var entry = new TravelHistoryEntry
        {
            UserAccountId = userId.Value,
            PlaceName = placeName,
            Country = Clean(request.Country, "Kazakhstan", 120),
            City = Clean(request.City, string.Empty, 120),
            TransportType = transport,
            RouteMode = routeMode,
            Budget = request.Budget,
            DurationHours = request.DurationHours,
            StartLatitude = request.StartLatitude,
            StartLongitude = request.StartLongitude,
            VisitedAt = request.VisitedAt?.ToUniversalTime() ?? DateTimeOffset.UtcNow,
            Notes = Clean(request.Notes, string.Empty, 1200)
        };

        _dbContext.TravelHistoryEntries.Add(entry);
        await _dbContext.SaveChangesAsync();

        return Ok(new { entry.Id, message = "Архивке сақталды." });
    }

    [AllowAnonymous]
    [HttpGet("/api/travel/tours")]
    public async Task<IActionResult> GetTours(
        [FromQuery] string? fromCity,
        [FromQuery] string? toCity,
        [FromQuery] string? transport,
        [FromQuery] decimal? maxPrice)
    {
        var query = _dbContext.TourOffers
            .AsNoTracking()
            .Where(offer => offer.IsActive);

        if (!string.IsNullOrWhiteSpace(fromCity))
        {
            var fromFilter = "%" + fromCity.Trim() + "%";
            query = query.Where(offer => EF.Functions.ILike(offer.FromCity, fromFilter));
        }

        if (!string.IsNullOrWhiteSpace(toCity))
        {
            var toFilter = "%" + toCity.Trim() + "%";
            query = query.Where(offer => EF.Functions.ILike(offer.ToCity, toFilter));
        }

        if (!string.IsNullOrWhiteSpace(transport) && !string.Equals(transport, "any", StringComparison.OrdinalIgnoreCase))
        {
            var normalized = NormalizeTransport(transport);
            query = query.Where(offer => offer.TransportType == normalized);
        }

        if (maxPrice is > 0)
        {
            query = query.Where(offer => offer.Price <= maxPrice.Value);
        }

        var tours = await query
            .OrderBy(offer => offer.Price)
            .ThenBy(offer => offer.DurationHours)
            .Take(80)
            .Select(offer => new
            {
                offer.Id,
                offer.Title,
                offer.Country,
                offer.FromCity,
                offer.ToCity,
                offer.TransportType,
                offer.Price,
                offer.DurationHours,
                offer.Description,
                offer.BookingUrl,
                offer.CreatedAt
            })
            .ToListAsync();

        return Ok(tours);
    }

    [HttpGet("/api/travel/tours/mine")]
    public async Task<IActionResult> GetMyTours()
    {
        var userId = TryGetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var tours = await _dbContext.TourOffers
            .AsNoTracking()
            .Where(offer => offer.OwnerAccountId == userId.Value)
            .OrderByDescending(offer => offer.CreatedAt)
            .Select(offer => new
            {
                offer.Id,
                offer.Title,
                offer.Country,
                offer.FromCity,
                offer.ToCity,
                offer.TransportType,
                offer.Price,
                offer.DurationHours,
                offer.Description,
                offer.BookingUrl,
                offer.IsActive,
                offer.CreatedAt
            })
            .ToListAsync();

        return Ok(tours);
    }

    [HttpPost("/api/travel/tours")]
    public async Task<IActionResult> AddTour([FromBody] CreateTourOfferRequest request)
    {
        var userId = TryGetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var title = Clean(request.Title, string.Empty, 160);
        var fromCity = Clean(request.FromCity, string.Empty, 120);
        var toCity = Clean(request.ToCity, string.Empty, 120);
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(fromCity) || string.IsNullOrWhiteSpace(toCity))
        {
            return BadRequest(new { error = "Тур атауы, қайдан және қайда өрістерін толтырыңыз." });
        }

        var transport = NormalizeTransport(request.TransportType);

        if (request.Price <= 0)
        {
            return BadRequest(new { error = "Баға 0-ден үлкен болуы керек." });
        }

        if (request.DurationHours <= 0)
        {
            return BadRequest(new { error = "Уақыт сағатпен көрсетілуі керек." });
        }

        var offer = new TourOffer
        {
            OwnerAccountId = userId.Value,
            Title = title,
            Country = Clean(request.Country, "Kazakhstan", 120),
            FromCity = fromCity,
            ToCity = toCity,
            TransportType = transport,
            Price = request.Price,
            DurationHours = request.DurationHours,
            Description = Clean(request.Description, string.Empty, 1200),
            BookingUrl = Clean(request.BookingUrl, string.Empty, 500),
            IsActive = true,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _dbContext.TourOffers.Add(offer);
        await _dbContext.SaveChangesAsync();

        return Ok(new { offer.Id, message = "Тур/билет ұсынысы қосылды." });
    }

    [HttpDelete("/api/travel/tours/{id:int}")]
    public async Task<IActionResult> DeleteTour(int id)
    {
        var userId = TryGetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var offer = await _dbContext.TourOffers
            .FirstOrDefaultAsync(item => item.Id == id && item.OwnerAccountId == userId.Value);

        if (offer is null)
        {
            return NotFound(new { error = "Тур табылмады немесе рұқсат жоқ." });
        }

        _dbContext.TourOffers.Remove(offer);
        await _dbContext.SaveChangesAsync();

        return Ok(new { message = "Тур өшірілді." });
    }

    [HttpPost("/api/travel/ai-plan")]
    public async Task<IActionResult> BuildAiPlan([FromBody] BuildAiPlanRequest request)
    {
        var userId = TryGetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var destination = Clean(request.Destination, "Kazakhstan", 120);
        var transport = NormalizeTransport(request.TransportType);
        var budget = request.Budget <= 0 ? 100000 : request.Budget;
        var availableHours = request.AvailableHours <= 0 ? 24 : request.AvailableHours;
        var routeMode = request.PreferScenicRoute ? "scenic" : "direct";
        var notes = Clean(request.Preferences, string.Empty, 400);

        var candidateTours = await _dbContext.TourOffers
            .AsNoTracking()
            .Where(offer => offer.IsActive)
            .Where(offer =>
                EF.Functions.ILike(offer.ToCity, "%" + destination + "%") ||
                EF.Functions.ILike(offer.Country, "%" + destination + "%"))
            .Where(offer => offer.TransportType == transport || offer.TransportType == "mixed")
            .OrderBy(offer => offer.Price)
            .Take(5)
            .ToListAsync();

        var history = await _dbContext.TravelHistoryEntries
            .AsNoTracking()
            .Where(entry => entry.UserAccountId == userId.Value)
            .OrderByDescending(entry => entry.VisitedAt)
            .Take(5)
            .ToListAsync();

        var fallbackPlan = BuildFallbackPlan(
            destination,
            transport,
            budget,
            availableHours,
            routeMode,
            notes,
            candidateTours,
            history);

        var aiPlan = await TryBuildPlanWithGroqAsync(
            destination,
            transport,
            budget,
            availableHours,
            routeMode,
            notes,
            candidateTours,
            history,
            fallbackPlan);

        return Ok(new
        {
            source = aiPlan.Source,
            plan = aiPlan.Plan,
            suggestions = candidateTours.Select(offer => new
            {
                offer.Title,
                offer.FromCity,
                offer.ToCity,
                offer.TransportType,
                offer.Price,
                offer.DurationHours,
                offer.BookingUrl
            })
        });
    }

    private int? TryGetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(userId, out var parsed) ? parsed : null;
    }

    private static string Clean(string? value, string fallback, int maxLength)
    {
        var text = (value ?? string.Empty).Trim();
        if (text.Length == 0)
        {
            return fallback;
        }

        return text.Length <= maxLength ? text : text[..maxLength];
    }

    private static string NormalizeTransport(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "mixed";
        }

        var normalized = value.Trim().ToLowerInvariant();
        return AllowedTransport.Contains(normalized) ? normalized : "mixed";
    }

    private static string BuildFallbackPlan(
        string destination,
        string transport,
        decimal budget,
        int availableHours,
        string routeMode,
        string notes,
        IReadOnlyCollection<TourOffer> offers,
        IReadOnlyCollection<TravelHistoryEntry> history)
    {
        var culture = CultureInfo.GetCultureInfo("ru-RU");
        var builder = new StringBuilder();
        builder.AppendLine($"Маршрут для {destination}");
        builder.AppendLine($"Транспорт: {transport}, бюджет: {budget.ToString("N0", culture)} ₸, время: {availableHours} ч.");
        builder.AppendLine($"Тип маршрута: {(routeMode == "scenic" ? "живописный" : "прямой")}.");

        if (offers.Count > 0)
        {
            var best = offers.OrderBy(item => item.Price).First();
            builder.AppendLine($"Оптимальный вариант: {best.Title} ({best.FromCity} → {best.ToCity}) за {best.Price.ToString("N0", culture)} ₸.");
        }
        else
        {
            builder.AppendLine("Подходящих готовых туров не найдено, рекомендую собрать маршрут вручную по карте.");
        }

        builder.AppendLine("План по времени:");
        builder.AppendLine("1) Дорога и заселение: 20% времени.");
        builder.AppendLine("2) Основные локации: 55% времени.");
        builder.AppendLine("3) Еда, отдых, запас: 25% времени.");

        if (history.Count > 0)
        {
            var recent = history.Take(3)
                .Select(item => $"{item.PlaceName} ({item.VisitedAt:dd.MM.yyyy})");
            builder.AppendLine("Ваши последние поездки: " + string.Join(", ", recent) + ".");
        }

        if (!string.IsNullOrWhiteSpace(notes))
        {
            builder.AppendLine($"Учтённые пожелания: {notes}.");
        }

        builder.AppendLine("Совет: зафиксируйте поездку в Архиве, чтобы AI точнее подбирал будущие маршруты.");
        return builder.ToString();
    }

    private async Task<AiPlanResult> TryBuildPlanWithGroqAsync(
        string destination,
        string transport,
        decimal budget,
        int availableHours,
        string routeMode,
        string notes,
        IReadOnlyCollection<TourOffer> offers,
        IReadOnlyCollection<TravelHistoryEntry> history,
        string fallbackPlan)
    {
        var groqKey = _configuration["Ai:GroqApiKey"];
        var groqModel = _configuration["Ai:GroqModel"] ?? "llama-3.1-8b-instant";

        if (string.IsNullOrWhiteSpace(groqKey))
        {
            return new AiPlanResult("local", fallbackPlan);
        }

        try
        {
            var client = _httpClientFactory.CreateClient();
            var systemPrompt = """
                Ты travel AI для Казахстана.
                Дай практичный маршрут: по времени, по бюджету и по логистике.
                Ответ структурируй:
                1) Краткий план (2-3 предложения)
                2) Маршрут по шагам
                3) Финансы (транспорт, еда, запас)
                4) Что посмотреть по пути
                5) Риски и советы
                Пиши на русском, кратко и по делу.
                """;

            var userPrompt = BuildAiUserPrompt(
                destination,
                transport,
                budget,
                availableHours,
                routeMode,
                notes,
                offers,
                history);

            var payload = new
            {
                model = groqModel,
                messages = new object[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = userPrompt }
                },
                temperature = 0.5,
                max_tokens = 700
            };

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json");

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", groqKey);
            var response = await client.PostAsync("https://api.groq.com/openai/v1/chat/completions", content);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Groq returned status {StatusCode}", response.StatusCode);
                return new AiPlanResult("local", fallbackPlan);
            }

            await using var stream = await response.Content.ReadAsStreamAsync();
            using var document = await JsonDocument.ParseAsync(stream);
            var plan = document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            if (string.IsNullOrWhiteSpace(plan))
            {
                return new AiPlanResult("local", fallbackPlan);
            }

            return new AiPlanResult("ai", plan.Trim());
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Groq call failed, fallback to local planner");
            return new AiPlanResult("local", fallbackPlan);
        }
    }

    private static string BuildAiUserPrompt(
        string destination,
        string transport,
        decimal budget,
        int availableHours,
        string routeMode,
        string notes,
        IReadOnlyCollection<TourOffer> offers,
        IReadOnlyCollection<TravelHistoryEntry> history)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Данные пользователя:");
        builder.AppendLine($"- Направление: {destination}");
        builder.AppendLine($"- Транспорт: {transport}");
        builder.AppendLine($"- Бюджет: {budget} ₸");
        builder.AppendLine($"- Время: {availableHours} часов");
        builder.AppendLine($"- Тип маршрута: {routeMode}");
        builder.AppendLine($"- Пожелания: {(string.IsNullOrWhiteSpace(notes) ? "нет" : notes)}");
        builder.AppendLine();
        builder.AppendLine("Доступные предложения:");

        if (offers.Count == 0)
        {
            builder.AppendLine("- Нет готовых предложений.");
        }
        else
        {
            foreach (var offer in offers)
            {
                builder.AppendLine($"- {offer.Title}: {offer.FromCity} -> {offer.ToCity}, {offer.TransportType}, {offer.Price} ₸, {offer.DurationHours} ч.");
            }
        }

        builder.AppendLine();
        builder.AppendLine("История поездок:");

        if (history.Count == 0)
        {
            builder.AppendLine("- История пуста.");
        }
        else
        {
            foreach (var item in history)
            {
                builder.AppendLine($"- {item.PlaceName}, {item.TransportType}, {item.VisitedAt:yyyy-MM-dd}");
            }
        }

        return builder.ToString();
    }

    private sealed record AiPlanResult(string Source, string Plan);

    public sealed class CreateHistoryEntryRequest
    {
        public string? PlaceName { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? TransportType { get; set; }
        public string? RouteMode { get; set; }
        public decimal? Budget { get; set; }
        public int? DurationHours { get; set; }
        public double? StartLatitude { get; set; }
        public double? StartLongitude { get; set; }
        public DateTimeOffset? VisitedAt { get; set; }
        public string? Notes { get; set; }
    }

    public sealed class CreateTourOfferRequest
    {
        public string? Title { get; set; }
        public string? Country { get; set; }
        public string? FromCity { get; set; }
        public string? ToCity { get; set; }
        public string? TransportType { get; set; }
        public decimal Price { get; set; }
        public int DurationHours { get; set; }
        public string? Description { get; set; }
        public string? BookingUrl { get; set; }
    }

    public sealed class BuildAiPlanRequest
    {
        public string? Destination { get; set; }
        public string? TransportType { get; set; }
        public decimal Budget { get; set; }
        public int AvailableHours { get; set; }
        public bool PreferScenicRoute { get; set; }
        public string? Preferences { get; set; }
    }
}
