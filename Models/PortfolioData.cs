namespace EnzoAllebrand.Models;

public sealed record ProfileInfo(
    string Name,
    string FirstName,
    int Age,
    string Role,
    string Company,
    string Department,
    string Location,
    string Headline,
    string Subheadline,
    string Email,
    string GitHubUrl,
    string LinkedInUrl,
    string InstagramUrl,
    string PhotoPath,
    string PhotoAlt,
    IReadOnlyList<string> BioParagraphs,
    WorkExperience Work,
    IReadOnlyList<ProjectItem> Projects,
    IReadOnlyList<SkillGroup> SkillGroups,
    IReadOnlyList<EducationItem> Education
);

public sealed record WorkExperience(
    string Since,
    string Summary,
    string ImagePath,
    string ImageAlt,
    string ImageCaption,
    IReadOnlyList<FocusArea> FocusAreas
);

public sealed record FocusArea(
    string Title,
    string Description
);

public sealed record ProjectItem(
    string Kind,
    string Title,
    string Description,
    IReadOnlyList<string> Highlights,
    IReadOnlyList<string> Stack,
    string LiveUrl,
    string DisplayUrl,
    string ImagePath,
    string ImageAlt
);

public sealed record SkillGroup(
    string Category,
    string Summary,
    IReadOnlyList<string> Items
);

public sealed record EducationItem(
    string Status,
    string Period,
    string Course,
    string Institution,
    string Description
);

public static class PortfolioContent
{
    private const int AgeYears = 20;

    public static ProfileInfo Default { get; } = new(
        Name: "Enzo Allebrand",
        FirstName: "Enzo",
        Age: AgeYears,
        Role: "Desenvolvedor Web",
        Company: "Abase Sistemas",
        Department: "Folha de Pagamento (RH)",
        Location: "Três de Maio, RS",
        Headline: "Desenvolvo sistemas web para gestão pública.",
        Subheadline: "Trabalho na Abase Sistemas, no time de Folha de Pagamento, com C#, ASP.NET Core, Ext JS e SQL. Fora do expediente, construo projetos pessoais e da faculdade para estudar arquitetura e banco de dados.",
        Email: "enzoedu445@gmail.com",
        GitHubUrl: "https://github.com/enzo-allebrand",
        LinkedInUrl: "https://www.linkedin.com/in/enzo-allebrand/",
        InstagramUrl: "https://www.instagram.com/enzo_alle/",
        PhotoPath: "/images/enzo-perfil.jpg",
        PhotoAlt: "Foto de Enzo Allebrand",
        BioParagraphs:
        [
            $"Tenho {AgeYears} anos, sou técnico em Mecatrônica pelo IFFar (Campus Santa Rosa) e curso Engenharia de Computação na SETREM, em Três de Maio.",
            "Trabalho com sistemas usados por prefeituras e servidores públicos, em que uma regra de negócio errada aparece direto no contracheque de alguém. Por isso gosto de código previsível, testado e fácil de manter.",
            "Nos projetos pessoais e da faculdade, vou além do que uso no dia a dia: busca textual no PostgreSQL, controle de concorrência, mensageria com Kafka e deploy com Docker no meu próprio servidor."
        ],
        Work: new(
            Since: "desde agosto de 2025",
            Summary: "Faço parte do time de Folha de Pagamento (RH). Desenvolvo e mantenho módulos do GespamWeb e do Portal do Servidor, os sistemas que prefeituras usam para gerir a vida funcional dos seus servidores.",
            ImagePath: "/images/projects/portal-servidor-login.webp",
            ImageAlt: "Tela de acesso de suporte do Portal do Servidor, com campos de usuário e senha vazios",
            ImageCaption: "Tela de acesso do suporte do Portal do Servidor. As telas internas não aparecem aqui porque exibem dados de servidores.",
            FocusAreas:
            [
                new(
                    "GespamWeb · Folha de Pagamento",
                    "Desenvolvimento e manutenção das rotinas e regras de RH do módulo de folha."
                ),
                new(
                    "API de Relatórios",
                    "Endpoints em ASP.NET Core que consolidam dados da folha para relatórios de gestão."
                ),
                new(
                    "Portal do Servidor",
                    "Melhorias de interface no portal em que o servidor consulta contracheque, férias e ponto."
                )
            ]
        ),
        Projects:
        [
            new(
                Kind: "Acadêmico · SETREM",
                Title: "Observatório CREPOP",
                Description: "Portal para consultar as Referências Técnicas em Psicologia do CREPOP/CFP. A busca mostra o trecho encontrado, a edição vigente e a página exata do documento original.",
                Highlights:
                [
                    "Busca full-text no PostgreSQL (índices GIN, to_tsvector e ts_headline) com destaque do trecho",
                    "Row Level Security, triggers de auditoria e versionamento de PDFs no banco",
                    "Clean Architecture em .NET 10, testes com xUnit + NSubstitute, Docker e manifestos Kubernetes"
                ],
                Stack: [".NET 10", "Razor Pages", "Dapper", "PostgreSQL", "PdfPig", "Docker"],
                LiveUrl: "https://psico.enzoallebrand.dev.br/",
                DisplayUrl: "psico.enzoallebrand.dev.br",
                ImagePath: "/images/projects/crepop-busca.webp",
                ImageAlt: "Tela de busca do Observatório CREPOP com o termo “sigilo profissional” destacado em dois documentos"
            ),
            new(
                Kind: "Projeto pessoal",
                Title: "BarberShop",
                Description: "Sistema de agendamento para barbearias. O cliente escolhe serviço, profissional e horário sem precisar de cadastro, e o dono acompanha a agenda em um painel administrativo.",
                Highlights:
                [
                    "Advisory locks do PostgreSQL (pg_advisory_xact_lock) impedem dois agendamentos no mesmo horário",
                    "API REST com JWT, senhas em PBKDF2-HMAC-SHA256, rate limiting e worker semanal para horários fixos",
                    "Painel com gráficos em ApexCharts; testes de regra de negócio e segurança com xUnit + NSubstitute"
                ],
                Stack: [".NET 10", "ASP.NET Core", "EF Core", "PostgreSQL", "JWT", "Docker"],
                LiveUrl: "https://barbershop.enzoallebrand.dev.br/",
                DisplayUrl: "barbershop.enzoallebrand.dev.br",
                ImagePath: "/images/projects/barbershop-agendamento.webp",
                ImageAlt: "Tela de agendamento do BarberShop com serviço, profissional, calendário e horários disponíveis"
            ),
            new(
                Kind: "Acadêmico · SETREM",
                Title: "Norte",
                Description: "App de finanças pessoais com contas, categorias, extrato e transferências. Os lançamentos passam por uma fila no Kafka, e a tela inicial mostra o saldo total, o saldo de cada conta e as últimas movimentações.",
                Highlights:
                [
                    "Lançamentos e transferências publicados no Apache Kafka (202 Accepted) e processados por um consumidor dedicado",
                    "Backend Maven multi-módulo (domain, implementation, application, infra, web) com JPA/Panache e JWT em cookie HttpOnly",
                    "SPA em Angular 22 com navegação superior no desktop, barra inferior no celular, extrato com busca e filtros e opção de ocultar valores"
                ],
                Stack: ["Java 17", "Quarkus", "Apache Kafka", "Angular 22", "PostgreSQL", "Docker"],
                LiveUrl: "https://financeiro.enzoallebrand.dev.br/",
                DisplayUrl: "financeiro.enzoallebrand.dev.br",
                ImagePath: "/images/projects/norte-painel.webp",
                ImageAlt: "Tela inicial do Norte com saldo total, entradas e saídas, saldo de três contas e últimas movimentações"
            )
        ],
        SkillGroups:
        [
            new(
                "No trabalho",
                "O que uso todo dia na Abase.",
                ["C#", ".NET", "ASP.NET Core", "Ext JS", "JavaScript", "SQL", "Sybase Anywhere 12"]
            ),
            new(
                "Nos projetos",
                "O que estudo e aplico fora do expediente.",
                ["PostgreSQL", "Dapper", "EF Core", "Java", "Quarkus", "Angular", "Apache Kafka"]
            ),
            new(
                "Infra e testes",
                "Para publicar e manter os projetos no ar.",
                ["Docker", "Kubernetes", "GitHub Actions", "xUnit", "NSubstitute", "Git"]
            )
        ],
        Education:
        [
            new(
                "Em andamento",
                "fev/2025 – previsão 2030",
                "Bacharelado em Engenharia de Computação",
                "SETREM · Três de Maio, RS",
                "Curso em paralelo ao trabalho na Abase. Os projetos Observatório CREPOP e Norte saíram das disciplinas."
            ),
            new(
                "Concluído",
                "fev/2022 – jan/2025",
                "Técnico em Mecatrônica",
                "IFFar · Campus Santa Rosa, RS",
                "Formação técnica em eletrônica, automação e programação."
            )
        ]
    );
}
