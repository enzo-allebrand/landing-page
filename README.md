# Enzo Allebrand — Landing Page

Landing page pessoal construída com **C#** e **ASP.NET Core Razor Pages (.NET 10)**, com visual moderno, limpo e responsivo.

## Estrutura do projeto

- `Models/PortfolioData.cs` — conteúdo da página (bio, experiência, projetos, stack e formação) centralizado em `record`s tipados.
- `Models/ContactFormInput.cs` & `Models/EmailSettings.cs` — validação do formulário (`DataAnnotations`) e configuração SMTP.
- `Services/SmtpContactEmailSender.cs` — envio real de e-mails via SMTP (`STARTTLS`) com `Reply-To` do visitante e backup em `App_Data/contact-messages.jsonl`.
- `Pages/Index.cshtml` & `Pages/Index.cshtml.cs` — página única por etapas com `OnPostAsync` (PRG + antiforgery).
- `Pages/Shared/_Layout.cshtml` — layout com menu lateral no mobile, trilho de seções no desktop, barra de progresso e alternância de tema claro/escuro (paleta do Observatório CREPOP, fonte Inter).
- `wwwroot/css/site.css` & `wwwroot/js/site.js` — CSS puro com `scroll-snap` (proximity) no desktop, revelação das seções ao rolar e drawer lateral no celular.
- `wwwroot/images/projects/` — capturas dos projetos (WebP) e a tela de acesso do suporte do Portal do Servidor.

## Como executar

```bash
dotnet run
```

Acesse `http://localhost:5080`.

## Configurar envio real de e-mail (Gmail SMTP)

Para receber as mensagens do formulário direto na sua caixa de entrada (`enzoedu445@gmail.com`) sem salvar senha no repositório:

1. Na sua Conta Google, ative a **Verificação em duas etapas** e gere uma **Senha de app** (16 caracteres).
2. Em desenvolvimento local, configure via `dotnet user-secrets`:

```bash
dotnet user-secrets init
dotnet user-secrets set "Email:SmtpUser" "enzoedu445@gmail.com"
dotnet user-secrets set "Email:SmtpPassword" "sua-senha-de-app-de-16-caracteres"
```

3. Em produção (Docker / VPS / servidor), defina as variáveis de ambiente:

```bash
Email__SmtpHost=smtp.gmail.com
Email__SmtpPort=587
Email__SmtpUser=enzoedu445@gmail.com
Email__SmtpPassword=sua-senha-de-app-de-16-caracteres
Email__FromEmail=enzoedu445@gmail.com
Email__ToEmail=enzoedu445@gmail.com
```
