# Contexto do redesign da landing page (dezembro de 2026)

Este documento registra o pedido, as interpretações e as decisões tomadas ao preparar o redesign da landing page. Serve para passar contexto a outra IA ou retomar o trabalho depois.

## 1. Pedido original

> Fazer ajustes na landing page para que ela tenha alta conversão e uma usabilidade boa, talvez com cards interativos para os projetos e mais alguns detalhes. Alterar o bloco do projeto Verba, que foi refatorado e não foi atualizado na landing. Extrair os prints de financeiro.enzoallebrand.dev.br. Gerar umas 3 opções de landing page, cada uma em um único HTML, para análise. Manter a identidade visual de `identidade-visual-enzo-allebrand.md`.

## 2. Como o pedido foi interpretado

- **Conversão**, para um portfólio pessoal de desenvolvedor, significa: um recrutador ou cliente entende em poucos segundos quem é o Enzo, vê prova concreta (projetos publicados e funcionando) e entra em contato com pouca fricção.
- Na prática, isso virou estas regras comuns às 3 opções:
  - Proposta clara no hero, com CTA primário (ver projetos) e secundário (contato).
  - Botão de contato sempre visível no header no desktop; no celular, um CTA fixo discreto que aparece depois do hero e some na seção de contato.
  - Prova logo abaixo do hero, só com fatos reais (empresa e desde quando, 3 projetos publicados, stack, formação).
  - CTA de contato repetido logo depois dos projetos.
  - Contato com baixa fricção: copiar e-mail, links (LinkedIn, GitHub, Instagram) e formulário curto (nome, e-mail, mensagem, com honeypot).
  - Navegação com seção ativa, acessível por teclado (foco visível, Esc fecha diálogos e drawer, foco preso em modal e devolvido ao fechar, ARIA correto).
  - Sem rolagem horizontal de 360px a 1440px, temas claro e escuro, `prefers-reduced-motion` respeitado.
- **Nenhum fato foi inventado**: sem números, clientes, depoimentos, métricas, disponibilidade ou telefone que não estejam em `Models/PortfolioData.cs` ou nos READMEs dos projetos.
- **Identidade visual** (arquivo `identidade-visual-enzo-allebrand.md`, fora deste repositório) seguida à risca: tokens claro/escuro da seção 6, Inter 400–700 como única fonte, script de tema no `<head>` com chave `theme`, monograma EA, raios 8/12/16, sombras da seção 5, contraste AA (nunca texto branco sobre `#3b82f6`; botões usam `--btn-bg`) e as regras "sem cara de template/IA" da seção 9 (sem numerar seções/cards, sem labels mono em caixa alta, sem ponto pulsante, títulos simples, sem trio de adjetivos, sem repetir grade de 3 cards iguais).

## 3. Projeto Verba → Norte

O refactor do repositório `poo-faculdade` (commit `05df66a`, "redesign minimalista bancario, navbar superior, responsividade e marca Norte") renomeou o app para **Norte — Finanças Pessoais**:

- Novo símbolo (duas barras sobre `#1e40af`), título `Norte — Finanças Pessoais`, chave de tema `norte_theme` (lê `lume_theme` e `verba_theme` como legado).
- Navegação superior no desktop, barra inferior no celular, tela "Extrato" com busca e filtros (Todos, Entradas, Saídas, Filtros), opção de ocultar valores.
- Backend sem mudança de arquitetura: Quarkus 3.39.5, Java 17, módulos Maven `domain`, `implementation`, `application`, `infra`, `web`; Kafka no tópico `financeiro-transacoes` com `202 Accepted`; Angular 22.
- O domínio continua `financeiro.enzoallebrand.dev.br`.

Alterações já feitas neste repositório:

- `Models/PortfolioData.cs`: título "Norte", nova descrição, destaques atualizados (inclui o módulo `implementation` e as mudanças de interface), imagem `norte-painel.webp`, novo alt, e "Verba" → "Norte" no texto da Formação.
- `wwwroot/images/projects/verba-painel.webp` removido.

## 4. Capturas de tela

- Formato da identidade (seção 10): WebP 1280×800, qualidade 0.84. A tela de celular é 390×844.
- A conta demo do Norte só tinha uma conta "teste" com R$ 90,00 e um lançamento "teste 2", o que rende um print fraco. Por isso as capturas do Norte foram feitas com **dados fictícios injetados no navegador**: o Playwright interceptou as respostas GET de `/api/Dashboard`, `/api/Conta/findAll`, `/api/Categoria/findAll` e `/api/Transacao/findAll` e devolveu dados de exemplo (Conta corrente, Reserva de emergência, Carteira, salário, freelance, aluguel, mensalidade etc.). Qualquer requisição que não fosse GET foi abortada. **Nada foi gravado no banco**; a única escrita real foi o login.
- Arquivos novos em `wwwroot/images/projects/`:
  - `norte-painel.webp` (tela inicial, tema claro)
  - `norte-extrato.webp` (extrato, tema claro)
  - `norte-painel-escuro.webp` (tela inicial, tema escuro)
  - `norte-mobile.webp` (tela inicial no celular, 390×844, exibir em retrato)
  - `crepop-acesso.webp` (tela de acesso pública do Observatório CREPOP)
  - `barbershop-inicio.webp` (página inicial pública do BarberShop, tema escuro)

## 5. As 3 opções (protótipos em `docs/prototipos/`)

São HTML únicos com CSS e JS inline; a única dependência externa é a fonte Inter. As imagens são referenciadas por caminho relativo (`../../wwwroot/images/...`), então abra os arquivos a partir desta pasta do repositório. O envio do formulário é simulado (mostra "Protótipo: no site real o envio usa o formulário atual (SMTP)").

### Opção 1 — Refinada (`opcao-1-refinada.html`)

Evolução da versão atual, mesma ordem de seções (hero com foto, Sobre, Experiência, Projetos, Stack, Formação, Contato).

- Faixa de fatos com divisórias logo abaixo do hero.
- Botão "Falar comigo" no header; no celular, barra fixa com "Copiar e-mail" e "Falar comigo".
- Projetos com chips de filtro (Todos, .NET, Java, Acadêmico, Pessoal) com contagem e `aria-pressed`.
- Layout dos cards varia: com 3 projetos, um card largo em destaque e dois menores; com 1 ou 2, cards largos alternando o lado da imagem.
- Hover/foco no card troca a captura pela segunda tela (crossfade), sem o card mudar de tamanho.
- Clique abre um `<dialog>` com galeria (setas, miniaturas, teclado ← →, contador "2 de 4"), descrição completa, destaques, stack e "Abrir projeto". No celular vira bottom sheet.
- Limitações: no toque não há hover; filtrando por Java ou Pessoal sobra um card largo sozinho.

### Opção 2 — Vitrine (`opcao-2-vitrine.html`)

Projetos antes da biografia.

- Hero compacto com foto lateral menor; em 1440×900 a vitrine já aparece na primeira dobra.
- Vitrine em ARIA tablist: lista vertical dos projetos à esquerda (no celular, chips roláveis com scroll-snap) e, à direita, um frame de navegador com o domínio real do projeto.
- Miniaturas trocam a tela com crossfade; a tela de celular do Norte aparece num frame de celular.
- Detalhes do projeto selecionado abaixo, com altura fixa para não pular o layout.
- Ordem: Projetos, Experiência (linha do tempo com captura), Sobre (texto corrido), Stack (linhas inline), Formação (lista), Contato no painel gradiente.
- Limitações: vão de ~50px nos detalhes de CREPOP e BarberShop no celular (altura do maior painel); as imagens dos projetos inativos carregam na abertura (~300 KB a mais).

### Opção 3 — Estudos de caso (`opcao-3-estudos-de-caso.html`)

Editorial, com mais profundidade técnica.

- Hero inteiro no painel gradiente de marca, com faixa de fatos abaixo.
- Cada projeto é uma linha expansível (accordion; várias podem ficar abertas). Fechada: miniatura, tipo, título, resumo, stack, domínio.
- Aberta: abas "Visão geral" (descrição e "O problema"), "Como funciona" (pares desafio → como resolvi, só com fatos do `PortfolioData.cs` e dos READMEs) e "Telas" (galeria; Norte com frame de celular).
- Contato em duas colunas (ações rápidas + formulário) e faixa de CTA após os estudos de caso.
- **Revisar a copy**: os textos de "O problema" e os desafios do BarberShop foram escritos a partir das descrições (o BarberShop não tem README). Exemplo: o "worker semanal" foi interpretado como horários fixos de clientes que cortam sempre no mesmo dia e hora.

### Recomendação

Opção 2 (projeto no ar aparecendo primeiro) combinada com o modal de detalhes da opção 1.

## 6. Perguntas em aberto

1. Qual opção seguir, ou quais partes misturar.
2. Disponibilidade: aberto a vagas, freelance ou ambos? Uma frase de disponibilidade no hero ajudaria a conversão, mas não foi incluída para não inventar.
3. Foto: a atual é uma selfie de espelho; uma foto de rosto funcionaria melhor nas três opções.

## 7. Observações fora deste repositório

- `identidade-visual-enzo-allebrand.md` ainda chama o projeto de "Verba" e cita a chave `verba_theme`; agora é Norte e `norte_theme`.
- O botão "Entrar" da tela de acesso do Observatório CREPOP parece usar o azul padrão do Bootstrap, não o `#1e40af` da identidade.

## 8. Próximos passos (depois da escolha)

Levar a opção escolhida para o projeto ASP.NET Core:

- `Pages/Index.cshtml`: marcação das seções, gerada a partir de `PortfolioContent.Default`.
- `Pages/Shared/_Layout.cshtml`: header com CTA de contato, drawer, CTA fixo no celular.
- `wwwroot/css/site.css` e `wwwroot/js/site.js`: estilos e interações (filtros, galeria, modal ou abas).
- `Models/PortfolioData.cs`: adicionar ao `ProjectItem` uma lista de telas (caminho, alt, legenda e se é retrato) para alimentar a galeria.
- Manter o formulário atual (`OnPostAsync`, antiforgery, honeypot, rate limit, SMTP).
