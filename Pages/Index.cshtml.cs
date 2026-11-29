using EnzoAllebrand.Models;
using EnzoAllebrand.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EnzoAllebrand.Pages;

public sealed class IndexModel : PageModel
{
    private readonly IContactEmailSender _emailSender;
    private readonly IContactRateLimiter _rateLimiter;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(
        IContactEmailSender emailSender,
        IContactRateLimiter rateLimiter,
        ILogger<IndexModel> logger)
    {
        _emailSender = emailSender;
        _rateLimiter = rateLimiter;
        _logger = logger;
    }

    public ProfileInfo Profile => PortfolioContent.Default;

    [BindProperty]
    public ContactFormInput Contact { get; set; } = new();

    [TempData]
    public string? ContactFeedback { get; set; }

    [TempData]
    public bool ContactEmailSent { get; set; }

    public string? RateLimitMessage { get; private set; }

    public bool HasFormErrors => !ViewData.ModelState.IsValid || !string.IsNullOrWhiteSpace(RateLimitMessage);

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        var clientIp = ResolveClientIp();

        // Descarta silenciosamente envios automatizados que preenchem o campo honeypot
        if (!string.IsNullOrWhiteSpace(Contact.Website))
        {
            _logger.LogWarning("Envio bloqueado pelo honeypot (IP: {ClientIp}).", clientIp);
            ContactFeedback = "Mensagem recebida. Obrigado pelo contato.";
            ContactEmailSent = true;
            return RedirectToPage("/Index", pageHandler: null, routeValues: null, fragment: "contato");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var rateLimit = _rateLimiter.TryAcquire(clientIp);
        if (!rateLimit.IsAllowed)
        {
            _logger.LogWarning("Rate limit excedido no formulário de contato (IP: {ClientIp}, retry: {RetryAfter}s).", clientIp, rateLimit.RetryAfterSeconds);
            Response.StatusCode = StatusCodes.Status429TooManyRequests;
            Response.Headers.RetryAfter = rateLimit.RetryAfterSeconds.ToString();
            RateLimitMessage = $"Limite de envios atingido (máximo de 2 mensagens por minuto). Aguarde cerca de {rateLimit.RetryAfterSeconds}s antes de tentar novamente.";
            return Page();
        }

        var result = await _emailSender.SendAsync(Contact, cancellationToken);
        ContactFeedback = result.FeedbackMessage;
        ContactEmailSent = result.EmailSent;

        return RedirectToPage("/Index", pageHandler: null, routeValues: null, fragment: "contato");
    }

    private string ResolveClientIp() =>
        HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
}
