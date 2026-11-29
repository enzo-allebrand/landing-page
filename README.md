# Enzo Allebrand — Landing Page

Landing page pessoal construída com **C#** e **ASP.NET Core Razor Pages (.NET 10)**, com visual moderno, limpo e responsivo.

## Estrutura do projeto

- `Models/PortfolioData.cs` — conteúdo da página (bio, atuação, stack e formação) centralizado em `record`s fortemente tipados.
- `Models/ContactFormInput.cs` — modelo e validações (`DataAnnotations`) do formulário de contato.
- `Services/ContactMessageStore.cs` — persistência local das mensagens recebidas em `App_Data/contact-messages.jsonl`.
- `Pages/Index.cshtml` & `Pages/Index.cshtml.cs` — página única com navegação por seções e `OnPostAsync` (PRG + antiforgery).
- `Pages/Shared/_Layout.cshtml` — layout minimalista com suporte a tema claro/escuro.
- `wwwroot/css/site.css` & `wwwroot/js/site.js` — estilos modernos em CSS puro e interações leves.
- `wwwroot/images/enzo-bege.jpg` — foto de perfil otimizada para web.

## Como executar

```bash
dotnet run
```

Depois acesse `http://localhost:5080`.

## Como personalizar

- **Textos, habilidades, experiência ou foto**: edite `Models/PortfolioData.cs`.
- **Cores e tipografia**: edite as variáveis CSS em `:root` e `[data-theme="dark"]` no topo de `wwwroot/css/site.css`.
