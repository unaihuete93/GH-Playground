# GH-Playground ⚽ 

GitHub repo used for demoing many GH courses.

# GitHub Copilot

Many more examples found at: https://github.com/github/awesome-copilot

NOTES:
- custom instructions are taken by default or path based
- custom prompts can be played (button) or in chat using / commands
- custom agents can be used in chat
- custom skills (only available in VS Code Insiders? check https://docs.github.com/en/copilot/concepts/agents/about-agent-skills)
- demo skill added at .github/skills/docs-page-writer/SKILL.md to create docs pages in the docs folder

## Copilot tool-use logging

The repository hook requires Python 3 with its standard library and logs the UTC date/time, session name or ID, and tool name to `.github/hooks/tool-use.log` without recording arguments or changing permission decisions. The log is ignored by Git. The dev container installs Python; rebuild an existing container to apply the change.

Select the Copilot session target in VS Code, trust the workspace, and start a new session to load the hook. Run a task that uses a tool and check the log. Hook availability also depends on organization policy. Cloud session logs are ephemeral.

# About

**FootballResultsWeb** has two server-rendered examples: ASP.NET Core Razor Pages in `dotnet/` and Spring Boot with Thymeleaf in `java/`. Both display the same 17 sample football results, relative match dates, responsive two-column layout, score colors and privacy page. The Java example uses local CSS and does not reproduce the intentionally vulnerable .NET demo endpoints.

## Features

- 📊 Display football match results with scores
- 🏆 Show competition names and match dates
- 🎨 Color-coded score badges (green for winner, red for loser, gray for draw)
- 📱 Responsive design using Bootstrap

## Tech Stack

- **.NET 10** - Target framework
- **ASP.NET Core** - Web framework
- **Razor Pages** - UI framework
- **Bootstrap** - CSS framework
- **Java 21**, **Spring Boot**, **Maven** and **Thymeleaf** - Java example

## Project Structure

```
├── dotnet/
│   ├── GH-Playground.sln       # .NET solution
│   ├── src/                    # Razor Pages app and Dockerfile
│   └── tests/                  # Existing xUnit tests
├── java/
│   ├── pom.xml                 # Maven build
│   └── src/
│       ├── main/               # MVC controller, service, templates and CSS
│       └── test/               # Service and rendered-page tests
├── docs/                       # Development instructions
└── README.md
```

## Dependabot Demo

This repository intentionally includes older, known-vulnerable NuGet package versions so customers can see GitHub Dependabot alerts and version updates in action.

The demo dependencies are intentionally pinned to vulnerable releases:

- `Newtonsoft.Json` 12.0.1
- `System.Text.Encodings.Web` 4.7.1
- `System.Security.Cryptography.Xml` 10.0.5
- `Magick.NET-Q16-AnyCPU` 14.14.0
- `SSH.NET` 2025.1.0

These references are meant for demonstration and should not be used in a production application without updating to a patched version.

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [JDK 21](https://adoptium.net/) and [Maven 3.6.3+](https://maven.apache.org/download.cgi) for Java
- Only the toolchain for the example you run is required. The dev container provides both.

### Build & Run

Run from the repository root:

```bash
dotnet build dotnet/GH-Playground.sln --configuration Release
dotnet test dotnet/GH-Playground.sln --configuration Release --no-build
dotnet run --project dotnet/src/FootballResultsWeb.csproj --no-launch-profile --urls http://localhost:5045
```

Open `http://localhost:5045`. For Java, use a separate terminal:

```bash
mvn --batch-mode -f java/pom.xml verify
mvn -f java/pom.xml spring-boot:run
```

Open `http://localhost:8080`. See [Running the examples](docs/running-examples.md)
for validation, Docker and troubleshooting instructions.

If Maven reports that `java/pom.xml` does not exist, change to the repository
root first or use the absolute POM path:

```bash
cd /workspaces/GH-Playground
mvn --batch-mode -f /workspaces/GH-Playground/java/pom.xml verify
mvn -f /workspaces/GH-Playground/java/pom.xml spring-boot:run
```

Keep the final Maven command running in the terminal. Verify it from another
terminal with:

```bash
curl --fail --head http://localhost:8080
```

CI builds and tests both examples. Azure deployment continues to publish only the .NET app.

## Using Spec Kit

[GitHub Spec Kit](https://github.com/github/spec-kit) supports specification-driven development: define what to build, create a plan, then implement it with GitHub Copilot.

### Set Up

Install [uv](https://docs.astral.sh/uv/getting-started/installation/) and ensure Git and Python 3.11+ are available. From the repository root, run:

```bash
uv tool install specify-cli --from git+https://github.com/github/spec-kit.git
specify init --here --ai copilot
```

Review any changes to existing files before committing. Open the repository in VS Code with GitHub Copilot enabled, then use the generated slash commands in Copilot Chat.

### Workflow

1. `/speckit.constitution` — Define project principles, such as accessibility, testing, and maintainability.
2. `/speckit.specify` — Describe a feature and its expected behavior, for example: “Allow users to filter football results by competition and date.”
3. `/speckit.clarify` — Resolve ambiguities in the specification before planning.
4. `/speckit.plan` — Create an implementation plan using .NET 10, ASP.NET Core Razor Pages, and Bootstrap.
5. `/speckit.tasks` — Break the plan into actionable tasks.
6. `/speckit.analyze` — Check consistency across the specification, plan, and tasks.
7. `/speckit.implement` — Implement the tasks, then review the changes and run builds and tests.

Spec Kit stores project principles in `.specify/` and feature specifications, plans, and tasks in `specs/`. Commit these artifacts alongside the implementation to keep requirements and code aligned.

