using EnzoAllebrand.Models;
using EnzoAllebrand.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EnzoAllebrand.Pages;

public sealed class IndexModel : PageModel
{
    private readonly IContactMessageStore _messageStore;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(IContactMessageStore messageStore, ILogger<IndexModel> logger)
    {
        _messageStore = messageStore;
        _logger = logger;
    }

    public ProfileInfo Profile => PortfolioContent.Default;

    [BindProperty]
    public ContactFormInput Contact { get; set; } = new();

    [TempData]
    public string? ContactFeedback { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        await _messageStore.SaveAsync(Contact, cancellationToken);
        _logger.LogInformation("Nova mensagem de contato recebida de {SenderName} ({SenderEmail}).", Contact.Name, Contact.Email);

        ContactFeedback = "Mensagem registrada com sucesso. Obrigado pelo contato — responderei o quanto antes.";
        return RedirectToPage("/Index", pageHandler: null, routeValues: null, fragment: "contato");
    }
}
