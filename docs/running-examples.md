# Running the Football Results Examples

## Overview

Run either example independently or run both side by side. Both render the same
17 sample results, competition names, relative dates and privacy page. Scores
are green for a winner, red for a loser and gray for a draw, with a yellow draw
label. The layout has one column below 768 pixels and two columns above it.

The Java example matches the football UI, not the intentionally vulnerable .NET
demo endpoints. The .NET demo remains unchanged and is not production-ready.

## Audience

- Developers running or comparing the .NET and Java examples.

## Prerequisites

- .NET 10 SDK for the Razor Pages example.
- JDK 21 and Maven 3.6.3 or later for the Spring Boot and Thymeleaf example.
- Network access for the first dependency restore.
- Optional: Docker for the .NET container.

The dev container provides both toolchains and forwards ports 5045, 7165 and
8080. Rebuild an existing container to apply its Java feature and extensions.
Run all commands below from the repository root.

## Steps

1. Build and test the relocated .NET solution:

   ```bash
   dotnet build dotnet/GH-Playground.sln --configuration Release
   dotnet test dotnet/GH-Playground.sln --configuration Release --no-build
   ```

2. Start the .NET app on a fixed HTTP port:

   ```bash
   dotnet run --project dotnet/src/FootballResultsWeb.csproj --no-launch-profile --urls http://localhost:5045
   ```

   Open `http://localhost:5045` and `http://localhost:5045/Privacy`.

3. In a separate terminal, compile, test and package Java:

   ```bash
   mvn --batch-mode -f java/pom.xml verify
   ```

4. Start Java using Maven:

   ```bash
   mvn -f java/pom.xml spring-boot:run
   ```

   Alternatively, run the packaged application:

   ```bash
   java -jar java/target/football-results-web-0.0.1-SNAPSHOT.jar
   ```

   Open `http://localhost:8080` and `http://localhost:8080/Privacy`. No database,
   JavaScript build or external stylesheets are required.

   If Maven reports that `java/pom.xml` does not exist, confirm the terminal is
   at `/workspaces/GH-Playground`, then use an absolute POM path:

   ```bash
   cd /workspaces/GH-Playground
   mvn --batch-mode -f /workspaces/GH-Playground/java/pom.xml verify
   mvn -f /workspaces/GH-Playground/java/pom.xml spring-boot:run
   ```

   Keep the Spring Boot process running and verify the HTTP response in a
   separate terminal:

   ```bash
   curl --fail --head http://localhost:8080
   ```

5. Optional: build and run the existing .NET Docker image with its app directory
   as the build context:

   ```bash
   docker build -t football-results-dotnet dotnet/src
   docker run --rm -p 5045:8080 football-results-dotnet
   ```

## Validation

- Both build commands succeed, and both test suites pass.
- Each home page shows 17 cards, beginning with Manchester United versus
  Liverpool and ending with Netherlands versus United States.
- Chelsea's score is red, Arsenal's is green, and Barcelona versus Real Madrid
  has gray scores and a draw label. There are five draws.
- Resize the browser to check the one-column and two-column layouts.
- Home and Privacy navigation works in each app. The privacy text is the same
  placeholder policy as the original example, not a production privacy policy.
- Dates are relative to the current local time of each app process.

CI runs the Java Maven `verify` lifecycle alongside the existing .NET jobs.
Azure CD continues to deploy only the .NET publish artifact; the Java JAR is
for local use. Dependabot monitors NuGet, Docker and Maven in their new locations.

## Troubleshooting

- **A root-level .NET build cannot find a project:** specify
  `dotnet/GH-Playground.sln`; the solution now lives inside `dotnet/`.
- **Maven reports an invalid Java release:** check `java -version` and
  `mvn --version`. Both must use JDK 21.
- **Port 8080 is already in use:** run
  `mvn -f java/pom.xml spring-boot:run -Dspring-boot.run.arguments=--server.port=8081`
  and open `http://localhost:8081`.
- **Java or Maven is missing in an existing Codespace:** rebuild the dev
  container and open a new terminal.
- **NuGet reports vulnerability warnings:** the .NET example intentionally
  retains demo dependencies. Do not copy them into production.

## Related Docs

- [Documentation Home](README.md)
- [Project README](../README.md)
- [CodeQL local demo](../codeql-queries/README.md)
- [Dev container configuration](../.devcontainer/devcontainer.json)
