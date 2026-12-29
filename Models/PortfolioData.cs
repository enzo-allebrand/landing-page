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

public sealed record ProjectShot(
    string Path,
    string Label,
    string Alt,
    bool IsPortrait = false
);

public sealed record ProjectItem(
    string Slug,
    string Kind,
    string Title,
    string Description,
    IReadOnlyList<string> Highlights,
    IReadOnlyList<string> Stack,
    string LiveUrl,
    string DisplayUrl,
    string ImagePath,
    string ImageAlt,
    IReadOnlyList<ProjectShot> Shots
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
        Subheadline: "Trabalho na Abase Sistemas, no time de Folha de Pagamento, com C#, ASP.NET Core, Ext JS e SQL. Fora do expediente, construo projetos pessoais e da faculdade para estudar arquitetura, segurança e banco de dados.",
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
            "Nos projetos pessoais e da faculdade, vou além do que uso no dia a dia: busca textual no PostgreSQL, controle de concorrência, workers recorrentes, Row Level Security e deploy com Docker no meu próprio servidor."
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
                Slug: "norte",
                Kind: "Projeto pessoal · base SETREM",
                Title: "Norte",
                Description: "App de finanças pessoais reescrito em .NET 10 a partir do trabalho da faculdade. Reúne contas, cartão de crédito com fatura e parcelas, contas a pagar, limites por categoria, importação do extrato do banco e uma agenda de gastos com lembrete diário no celular.",
                Highlights:
                [
                    "Agenda com lembrete diário por Web Push (VAPID) em site instalável no Android e no iPhone, e importação de extrato OFX/CSV com um leitor por banco (Strategy), conferência, sugestão de categoria e aviso de repetidos",
                    "Fatura do cartão com parcelas, contas a pagar, lançamentos fixos por dia útil com feriados nacionais (LancamentoFixoWorker) e painel com o gasto estimado do mês",
                    "API e Razor Pages separados em .NET 10 com EF Core, código por e-mail no cadastro e na recuperação de senha, JWT com sessão deslizante, advisory locks do PostgreSQL contra duplicidade e xUnit v3 + NSubstitute"
                ],
                Stack: [".NET 10", "ASP.NET Core", "Razor Pages", "EF Core", "PostgreSQL", "Web Push", "Docker"],
                LiveUrl: "https://financeiro.enzoallebrand.dev.br/",
                DisplayUrl: "financeiro.enzoallebrand.dev.br",
                ImagePath: "/images/projects/norte-painel.webp",
                ImageAlt: "Tela inicial do Norte com saldo total, contas que precisam de atenção e saldo das contas e do cartão",
                Shots:
                [
                    new("/images/projects/norte-painel.webp", "Tela inicial", "Tela inicial do Norte com saldo total, contas que precisam de atenção e saldo das contas e do cartão"),
                    new("/images/projects/norte-painel-escuro.webp", "Tema escuro", "Tela inicial do Norte no tema escuro, com saldo total, contas que precisam de atenção e saldo das contas"),
                    new("/images/projects/norte-agenda.webp", "Agenda", "Agenda do Norte com o calendário de dezembro, o gasto de cada dia, os totais do mês e os lançamentos do dia selecionado"),
                    new("/images/projects/norte-graficos.webp", "Painel", "Painel do Norte com o gasto acumulado no mês comparado ao anterior, limites por categoria e gasto estimado"),
                    new("/images/projects/norte-fatura.webp", "Fatura do cartão", "Fatura do cartão de crédito no Norte com total, fechamento, vencimento, limite disponível e compras parceladas"),
                    new("/images/projects/norte-contas-a-pagar.webp", "Contas a pagar", "Contas a pagar no Norte com vencimento, etiqueta das mensais e botão para pagar cada uma"),
                    new("/images/projects/norte-importacao.webp", "Importação", "Importação de extrato no Norte com a escolha do banco, as movimentações do arquivo, a categoria sugerida e a seleção do que gravar"),
                    new("/images/projects/norte-fixos.webp", "Lançamentos fixos", "Tela de lançamentos fixos do Norte com regras de dia útil, dia do mês e semanal, além da próxima data de lançamento"),
                    new("/images/projects/norte-relatorio.webp", "Relatório", "Relatório do extrato do Norte com filtros por período, totais por categoria e exportação em CSV e PDF"),
                    new("/images/projects/norte-extrato.webp", "Extrato", "Extrato do Norte com busca, filtros, totais e etiquetas de parcela e de lançamento fixo"),
                    new("/images/projects/norte-mobile.webp", "No celular", "Tela inicial do Norte no celular, com saldo total, contas que precisam de atenção, botão de novo lançamento e barra de navegação inferior", IsPortrait: true)
                ]
            ),
            new(
                Slug: "crepop",
                Kind: "Acadêmico · SETREM",
                Title: "Observatório CREPOP",
                Description: "Portal para consultar as Referências Técnicas em Psicologia do CREPOP/CFP. A busca mostra o trecho encontrado, a edição vigente e a página exata do documento original.",
                Highlights:
                [
                    "Busca full-text no PostgreSQL (índices GIN, to_tsvector e ts_headline com cronômetro em ms) e extração de texto de PDFs com PdfPig",
                    "Row Level Security (app.current_user_id), triggers de auditoria, guardrails contra CPF e versionamento de PDFs no banco",
                    "API e Web separados em .NET 10 com Dapper, JWT com sessão deslizante e políticas por perfil, LogErro com código, testes SqlInjectionGuard (xUnit + NSubstitute), Docker e Kubernetes"
                ],
                Stack: [".NET 10", "ASP.NET Core", "Razor Pages", "Dapper", "PostgreSQL", "PdfPig", "Docker"],
                LiveUrl: "https://psico.enzoallebrand.dev.br/",
                DisplayUrl: "psico.enzoallebrand.dev.br",
                ImagePath: "/images/projects/crepop-busca.webp",
                ImageAlt: "Tela de busca do Observatório CREPOP com o termo “sigilo profissional” destacado em dois documentos",
                Shots:
                [
                    new("/images/projects/crepop-busca.webp", "Busca", "Tela de busca do Observatório CREPOP com o termo “sigilo profissional” destacado em dois documentos"),
                    new("/images/projects/crepop-acesso.webp", "Tela de acesso", "Tela de acesso do Observatório CREPOP, com a apresentação do acervo à esquerda e o formulário de e-mail e senha à direita")
                ]
            ),
            new(
                Slug: "barbershop",
                Kind: "Projeto pessoal",
                Title: "BarberShop",
                Description: "Sistema de agendamento para barbearias com múltiplos profissionais. O cliente agenda sem cadastro ou cria perfil para gerenciar horários fixos e foto com recorte circular, enquanto o dono acompanha tudo no painel administrativo.",
                Highlights:
                [
                    "Perfil de usuário com recorte circular de foto em Canvas (validação por magic-bytes), horários fixos recorrentes e AgendadorFixoWorker semanal",
                    "Advisory locks do PostgreSQL (pg_advisory_xact_lock) impedem agendamentos duplicados no mesmo horário e profissional",
                    "API e Web separados em .NET 10 com EF Core, JWT, PBKDF2-HMAC-SHA256, CSP, auditoria (LogOperacoes), LogErro com código e testes com xUnit + NSubstitute"
                ],
                Stack: [".NET 10", "ASP.NET Core", "Razor Pages", "EF Core", "PostgreSQL", "JWT", "Docker"],
                LiveUrl: "https://barbershop.enzoallebrand.dev.br/",
                DisplayUrl: "barbershop.enzoallebrand.dev.br",
                ImagePath: "/images/projects/barbershop-agendamento.webp",
                ImageAlt: "Tela de agendamento do BarberShop com serviço, profissional, calendário e horários disponíveis",
                Shots:
                [
                    new("/images/projects/barbershop-agendamento.webp", "Agendamento", "Tela de agendamento do BarberShop com serviço, profissional, calendário e horários disponíveis"),
                    new("/images/projects/barbershop-inicio.webp", "Página inicial", "Página inicial do BarberShop no tema escuro, com o título “O corte certo. No seu tempo.” e o botão Agendar agora")
                ]
            )
        ],
        SkillGroups:
        [
            new(
                "No trabalho",
                "O que uso todo dia na Abase Sistemas para desenvolver e manter rotinas de gestão pública.",
                ["C#", ".NET", "ASP.NET Core", "Ext JS", "JavaScript", "SQL", "Sybase Anywhere 12"]
            ),
            new(
                "Nos projetos",
                "O que estudo e aplico fora do expediente.",
                ["PostgreSQL", "EF Core", "Dapper", "Razor Pages", "Java", "Quarkus", "Angular", "Apache Kafka"]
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
                "Curso em paralelo ao trabalho na Abase. O Observatório CREPOP e a primeira versão do Norte (em Java/Quarkus) saíram das disciplinas."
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
