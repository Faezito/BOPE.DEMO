# BOPE — Sistema de Gestão para ONG

Sistema web desenvolvido para apoiar a gestão operacional de uma ONG do Rio de Janeiro. Cobre desde o cadastro de pessoas e atendimentos sociais até controle financeiro, agenda interna e relatórios gerenciais.

Este repositório é uma versão pública do projeto, com dados sensíveis removidos.

---

## Sobre o projeto

O BOPE foi o primeiro sistema completo desenvolvido pelo autor. Nasceu de uma necessidade real: dar à ONG uma ferramenta centralizada para gerenciar pessoas atendidas, projetos sociais, cursos, distribuição de cestas básicas e movimentações financeiras.

**Stack principal:** ASP.NET Core 8 MVC · jQuery · SQL Server · Entity Framework Core + Dapper · Bootstrap 5

---

## Módulos do sistema

### Pessoas e Interessados
Cadastro completo de pessoas físicas com endereço (integração com ViaCEP), dados de contato, bairro e situação. Fluxo de interessados com etapa de integração antes de se tornarem beneficiários ativos.

### Atendimentos Sociais
Agendamento e registro de atendimentos por área de especialização (jurídico, psicológico, médico, etc.). Visão de agenda por especialista e histórico por paciente.

### Médicos e Especialistas
Cadastro de profissionais voluntários com especialidades e áreas de atuação, vinculados ao módulo de atendimentos.

### Professores e Estudos
Gestão de professores, turmas e projetos de estudo. Registro de chamada com suporte a modalidade presencial e em casa. Relatório de presenças.

### Cesta Básica
Controle de beneficiários da cesta básica (colaboradores e estudantes), com registro de entregas e histórico por período.

### Financeiro
Lançamento de movimentações financeiras com upload de nota fiscal (imagem). Filtro por mês/ano e tipo. Geração de comprovante em PDF.

### Agenda Interna
Calendário interno da ONG com suporte a eventos, datas especiais e anotações por dia. Visualização mensal com destaque para feriados (via API externa).

### Relatórios
- **Relatório de Alunos:** presença, estudos e projetos com gráficos.
- **Relatório de Atendimentos:** distribuição por área e por pessoa atendida.
- Exportação de dados para Excel.

### Pessoas Jurídicas
Cadastro de empresas parceiras com horários de funcionamento.

### Configurações e Cadastros de Apoio
Gerenciamento de: bairros, setores, tipos, especialidades, projetos, endereços e usuários do sistema.

### Área Administrativa
Gerenciamento de usuários com controle de tipo/nível de acesso.

---

## Arquitetura

O projeto segue uma arquitetura em camadas com separação clara de responsabilidades:

```
BOPE.DEMO/
├── BOPE/               # Projeto web principal (Controllers, Views, Libraries)
├── Z1.Model/           # Models, ViewModels e entidades de domínio
├── Z2.Servicos/        # Camada de serviços e regras de negócio
├── Z3.DataAccess/      # Acesso a dados (EF Core + Dapper, Migrations)
├── Z4.Bibliotecas/     # Utilitários e extensões reutilizáveis
└── Z5.API/             # Web API auxiliar (backup, ofuscação de dados)
```

A camada de dados utiliza **EF Core** para operações com Migrations e **Dapper** para consultas SQL mais complexas (stored procedures e views).

---

## Tecnologias e dependências principais

| Camada | Tecnologias |
|---|---|
| Frontend | Bootstrap 5, jQuery, Select2, SweetAlert2, Summernote, ECharts, jQuery Mask |
| Backend | ASP.NET Core 8 MVC, C#, Serilog |
| ORM / Data | Entity Framework Core 8, Dapper |
| Banco de dados | SQL Server |
| PDF | iText7, QuestPDF |
| E-mail | MailKit, templates HTML |
| Storage | Cloudinary, Amazon S3 |
| IA | Google Gemini (via `Google_GenerativeAI`) |
| Auth | Cookie Authentication, Google OAuth |
| Outros | ViaCEP (endereços), API de Feriados, BCrypt |

---

## Funcionalidades técnicas notáveis

- **Sistema de autorização por tipo de usuário** — Attribute `[Autorizacoes(Tipos = "1,2,3")]` aplicado nos controllers, com suporte a retorno JSON para requisições AJAX.
- **Middleware de tratamento de erros** — Captura global com log em arquivo via Serilog.
- **Log de erros no banco** — Tabela `LogsDeErro` para rastreabilidade de exceções em produção.
- **Sessão e Data Protection** — Sessão HTTP com cookies seguros e proteção de chaves persistida em disco.
- **Background service** — `ManterAPIOnlineService` mantém a API auxiliar (Z5.API) ativa.
- **View Components reutilizáveis** — Dropdowns padronizados para entidades como bairros, projetos, professores, setores, etc.
- **Templates de e-mail em HTML** — Arquivos `.html` em `wwwroot/templates/Email/` renderizados dinamicamente.
- **Integração com IA** — Serviço de prompt via Google Gemini para funcionalidades assistidas.
- **API de backup** — Z5.API com endpoint de backup e ofuscação de dados sensíveis.

---
## Acesso

- Acesse em https://bope-demo.runasp.net
- Entre com os dados abaixo, para acessar todos os módulos do sistema (com banco de dados ofuscado)
  
  **Dados do usuário de testes**
  ```bash
    Usuario: testador
    Senha: teste123
  ```
  
---

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- SQL Server (local ou remoto)
- Visual Studio 2022+ ou VS Code com extensão C#

---

## Configuração e execução

**1. Clone o repositório**
```bash
git clone https://github.com/Faezito/BOPE.DEMO.git
cd BOPE.DEMO
```

**2. Configure a connection string**

Em `BOPE/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DB": "Server=SEU_SERVIDOR;Database=BOPE;User Id=usuario;Password=senha;TrustServerCertificate=True;"
  }
}
```

**3. Execute as migrations**
```bash
cd BOPE
dotnet ef database update --project ../Z3.DataAccess
```

**4. Execute o projeto**
```bash
dotnet run --project BOPE
```

O sistema estará disponível em `https://localhost:7xxx`. O login padrão é configurado diretamente no banco após a criação do primeiro usuário administrador.

---

## Variáveis de ambiente / configurações adicionais

| Chave | Descrição |
|---|---|
| `ConnectionStrings:DB` | Connection string do banco principal |
| Cloudinary | Configurado via `appsettings.json` para upload de imagens |
| Amazon S3 | Armazenamento alternativo de arquivos |
| Google OAuth | Credenciais de login social via `Microsoft.AspNetCore.Authentication.Google` |
| Gemini API | Token e modelo configurados via tabela de APIs no banco |
| SMTP | Configuração de e-mail para envio de senhas e notificações |

---

## Observações

- Este repositório é uma **versão de demonstração** — dados reais e credenciais foram removidos.
- O projeto foi desenvolvido como primeiro sistema completo do autor, com foco em entrega funcional para uma ONG real.
- A API auxiliar (`Z5.API`) opera independentemente e é usada internamente para operações de backup e anonimização de dados.

---

## Autor

**Matheus Faé**
Desenvolvedor Full-Stack — Canela, RS

[![GitHub](https://img.shields.io/badge/GitHub-Faezito-181717?style=flat&logo=github)](https://github.com/Faezito)
