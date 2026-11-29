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
    string LinkedInUrl,
    string InstagramUrl,
    string PhotoPath,
    string PhotoAlt,
    IReadOnlyList<string> BioParagraphs,
    IReadOnlyList<FocusArea> CurrentFocusAreas,
    IReadOnlyList<SkillGroup> SkillGroups,
    IReadOnlyList<EducationItem> Education
);

public sealed record FocusArea(
    string Index,
    string Title,
    string Description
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
        Headline: "Desenvolvedor Web focado em sistemas críticos para gestão pública.",
        Subheadline: "Atuo no desenvolvimento e manutenção do Gespam Web na Abase Sistemas, combinando C#, ASP.NET Core, Ext JS e bancos relacionais para entregar software confiável e eficiente.",
        Email: "enzoedu445@gmail.com",
        LinkedInUrl: "https://www.linkedin.com/in/enzo-allebrand/",
        InstagramUrl: "https://www.instagram.com/enzo_alle/",
        PhotoPath: "/images/enzo-bege.jpg",
        PhotoAlt: "Foto de Enzo Allebrand",
        BioParagraphs:
        [
            "Tenho 20 anos, sou técnico em Mecatrônica formado pelo IFFar – Campus Santa Rosa e atualmente curso Engenharia de Computação na SETREM.",
            "Na Abase Sistemas, em Três de Maio – RS, trabalho como Desenvolvedor Web no setor de Folha de Pagamento (RH), contribuindo diariamente na evolução do Gespam Web. Meu foco está em escrever código claro, manter regras de negócio consistentes e construir soluções práticas que atendam tanto aos usuários quanto às exigências da gestão pública."
        ],
        CurrentFocusAreas:
        [
            new(
                "01",
                "Módulo de Folha de Pagamento",
                "Desenvolvimento e manutenção contínua de rotinas e regras de RH no Gespam Web, garantindo precisão, conformidade e estabilidade operacional."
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
