using EnzoAllebrand.Models;
using EnzoAllebrand.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EnzoAllebrand.Pages;

public sealed class IndexModel : PageModel
{
    private readonly IContactEmailSender _emailSender;

    public IndexModel(IContactEmailSender emailSender)
    {
        _emailSender = emailSender;
    }

    public ProfileInfo Profile => PortfolioContent.Default;

    [BindProperty]
    public ContactFormInput Contact { get; set; } = new();

    [TempData]
    public string? ContactFeedback { get; set; }

    [TempData]
    public bool ContactEmailSent { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var result = await _emailSender.SendAsync(Contact, cancellationToken);
        ContactFeedback = result.FeedbackMessage;
        ContactEmailSent = result.EmailSent;

        return RedirectToPage("/Index", pageHandler: null, routeValues: null, fragment: "contato");
    }
}
