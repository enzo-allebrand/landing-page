using EnzoAllebrand.Models;
using EnzoAllebrand.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection(EmailSettings.SectionName));
builder.Services.AddRazorPages();
builder.Services.AddSingleton<IContactMessageStore, FileContactMessageStore>();
builder.Services.AddTransient<IContactEmailSender, SmtpContactEmailSender>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();

app.Run();
