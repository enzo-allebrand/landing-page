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
    IReadOnlyList<FocusArea> CurrentFocusAreas,
    IReadOnlyList<ProjectItem> Projects,
    IReadOnlyList<SkillGroup> SkillGroups,
    IReadOnlyList<EducationItem> Education
);

public sealed record FocusArea(
    string Index,
    string Title,
    string Description
);

public sealed record ProjectItem(
    string Index,
    string Category,
    string Title,
    string Description,
    IReadOnlyList<string> Highlights,
    IReadOnlyList<string> Stack,
    string LiveUrl,
    string DisplayUrl
);

public sealed record SkillGroup(
    string Category,
    string Summary,
    IReadOnlyList<string> Items
);

public sealed record EducationItem(
    string Status,
    string Course,
    string Institution,
    string Description
);

public static class PortfolioContent
{
    public static ProfileInfo Default { get; } = new(
        Name: "Enzo Allebrand",
        FirstName: "Enzo",
        Age: 20,
        Role: "Desenvolvedor Web",
        Company: "Abase Sistemas",
        Department: "Folha de Pagamento · RH",
        Location: "Três de Maio, RS",
        Headline: "Desenvolvedor Web focado em sistemas para gestão pública.",
        Subheadline: "Atuo no desenvolvimento e manutenção do GespamWeb e Portal do Servidor na Abase Sistemas, combinando C#, ASP.NET Core, Ext JS e bancos relacionais para entregar software confiável e eficiente.",
        Email: "enzoedu445@gmail.com",
        GitHubUrl: "https://github.com/enzo-allebrand",
        LinkedInUrl: "https://www.linkedin.com/in/enzo-allebrand/",
        InstagramUrl: "https://www.instagram.com/enzo_alle/",
        PhotoPath: "/images/enzo-bege.jpg",
        PhotoAlt: "Foto de Enzo Allebrand",
        BioParagraphs:
        [
            "Tenho 20 anos, sou técnico em Mecatrônica formado pelo IFFar – Campus Santa Rosa e atualmente curso Engenharia de Computação na SETREM.",
            "Na Abase Sistemas, em Três de Maio – RS, trabalho como Desenvolvedor Web no setor de Folha de Pagamento (RH), contribuindo diariamente na evolução do GespamWeb e no Portal do Servidor. Meu foco está em escrever código claro, manter regras de negócio consistentes e construir soluções práticas que atendam tanto aos usuários quanto às exigências da gestão pública."
        ],
        CurrentFocusAreas:
        [
            new(
                "01",
                "Módulo de Folha de Pagamento",
                "Desenvolvimento e manutenção contínua de rotinas e regras de RH no GespamWeb, garantindo precisão, conformidade e estabilidade operacional."
            ),
            new(
                "02",
                "API de Relatórios",
                "Construção e evolução de endpoints em ASP.NET Core para extração e consolidação de dados estratégicos voltados à gestão pública."
            ),
            new(
                "03",
                "Portal do Servidor",
                "Melhorias de interface e experiência de uso para conectar servidores públicos às suas informações de forma simples, rápida e segura."
            )
        ],
        Projects:
        [
            new(
                Index: "01",
                Category: "Acervo Técnico · Políticas Públicas",
                Title: "Observatório CREPOP",
                Description: "Portal web em Clean Architecture para consulta qualificada às Referências Técnicas em Psicologia (CREPOP/CFP), com busca textual avançada, rastreabilidade de legislação e proteção ao sigilo profissional.",
                Highlights:
                [
                    "Busca full-text em PostgreSQL com índices GIN, to_tsvector e destaque de trechos (ts_headline)",
                    "Row Level Security (RLS), triggers de auditoria, versionamento atômico de PDFs e guardrails LGPD no banco",
                    "Deploy containerizado com Docker, manifestos Kubernetes e suíte de testes em xUnit + Moq"
                ],
                Stack: [".NET 10", "Razor Pages", "Dapper", "PostgreSQL", "RLS & Triggers", "PdfPig", "Docker"],
                LiveUrl: "https://psico.enzoallebrand.dev.br/",
                DisplayUrl: "psico.enzoallebrand.dev.br"
            ),
            new(
                Index: "02",
                Category: "Web API & Gestão · Agendamento",
                Title: "BarberShop",
                Description: "Plataforma completa de agendamento e gestão para barbearias em arquitetura em camadas, unindo API REST segura, painel web responsivo, agendamento recorrente automatizado e controle de concorrência.",
                Highlights:
                [
                    "Prevenção a duplo agendamento via transações e PostgreSQL Advisory Locks (pg_advisory_xact_lock)",
                    "Autenticação JWT Bearer, hash PBKDF2-HMAC-SHA256, rate limiting nativo e worker semanal para horários fixos",
                    "Painel administrativo com dashboard em ApexCharts e testes unitários de negócio e segurança em xUnit + Moq"
                ],
                Stack: [".NET 10", "ASP.NET Core API", "Razor Pages", "EF Core", "PostgreSQL", "JWT", "Docker"],
                LiveUrl: "https://barbershop.enzoallebrand.dev.br/",
                DisplayUrl: "barbershop.enzoallebrand.dev.br"
            ),
            new(
                Index: "03",
                Category: "Projeto Acadêmico · Java & Angular",
                Title: "Gestão Financeira",
                Description: "Aplicação full-stack de controle financeiro pessoal em Clean Architecture multi-módulo com Quarkus (Java 17), Apache Kafka para ingestão assíncrona sob alta carga e SPA em Angular 22.",
                Highlights:
                [
                    "Ingestão assíncrona de transações e transferências via Apache Kafka (202 Accepted) com cache e consumidor dedicado",
                    "Backend Maven multi-módulo (domain, application, infra, web) com JPA/Panache, PostgreSQL e autenticação JWT via Cookie HttpOnly",
                    "Dashboard em Angular 22 com saldos por conta, CRUD protegido de contas/categorias e filtros combinados"
                ],
                Stack: ["Java 17", "Quarkus", "Apache Kafka", "Angular 22", "PostgreSQL", "JWT", "Docker"],
                LiveUrl: "https://financeiro.enzoallebrand.dev.br/",
                DisplayUrl: "financeiro.enzoallebrand.dev.br"
            )
        ],
        SkillGroups:
        [
            new(
                "Backend & Plataforma .NET",
                "Arquitetura web, APIs e regras de negócio estruturadas.",
                ["C#", ".NET", "ASP.NET Core", "Razor Pages", "APIs REST"]
            ),
            new(
                "Frontend & Interface Web",
                "Interfaces corporativas responsivas e manutenção de aplicações ricas.",
                ["Ext JS", "JavaScript", "HTML5", "CSS3"]
            ),
            new(
                "Bancos de Dados Relacionais",
                "Consultas SQL otimizadas, integridade e modelagem para alto volume de regras.",
                ["SQL", "PostgreSQL", "Sybase Anywhere 12"]
            )
        ],
        Education:
        [
            new(
                "Em andamento",
                "Bacharelado em Engenharia de Computação",
                "SETREM · Três de Maio, RS",
                "Aprofundamento em engenharia de software, estruturas de dados, arquitetura de sistemas e fundamentos computacionais."
            ),
            new(
                "Concluído",
                "Técnico em Mecatrônica",
                "IFFar – Campus Santa Rosa",
                "Base sólida em lógica, eletrônica, automação e resolução analítica de problemas técnicos."
            )
        ]
    );
}
