# Project Portfolio

**John Johnson | B.S. Computer Science | Arizona State University**

Selected software engineering projects and implementation evidence in C#, C++, JavaScript and Unity. Each entry distinguishes original source, build or validation evidence, and any limitations.

[Selected projects](#selected-projects) · [Unity development](#independent-development-directive-zero) · [Software engineering](#software-engineering-and-full-stack) · [Testing and QA](#software-testing-and-quality-assurance) · [Gameplay programming](#gameplay-programming)

## Selected Projects

<a id="featured-project"></a>

### 1. Procedural Level Map Generator

**C# · .NET 8 · JavaScript · HTTP/JSON**

Standalone, interactive procedural level generator for Directive Zero. Built seeded graph generation, branching route progression, a browser-based map viewer and deterministic replay.

[Project and setup](https://github.com/LevelSixty8/procedural-level-map-generator#getting-started) · [Source repository](https://github.com/LevelSixty8/procedural-level-map-generator) · [Automated validation](https://github.com/LevelSixty8/procedural-level-map-generator/actions/runs/50152141812)

Validation covers 600 combinations of map profiles, seeds and party sizes, plus separate forced-fallback fixtures.

<a id="academic-service-development"></a>

### 2. WCF and REST Service Applications

**C# · .NET Framework 4.8 · WCF · SOAP · REST · ASP.NET MVC · Windows Forms · XML**

Arizona State University coursework implementing service contracts, desktop and web clients, asynchronous HTTP requests, and XML-backed messaging with persistent state.

[Technical documentation](projects/wcf-client-service.md) · [Original source and build instructions](projects/wcf-client-service/source/) · [Verified Windows build](https://github.com/LevelSixty8/ProjectPortfolio/actions/runs/51495486691)

All four Visual Studio solutions compiled after restoring dependencies. Historical functional evidence is documented separately from the fresh build.

<a id="academic-c-case-studies"></a>
<a id="c-algorithms-and-language-processing"></a>

### 3. C++ Algorithms and Language Processing

**C++ · Data structures · Recursive parsing · Semantic validation**

Three Arizona State University projects demonstrating graph algorithms, intermediate representation generation and polynomial processing.

| Project | Implementation source | Technical documentation |
| --- | --- | --- |
| Graph Algorithms | [Source and build instructions](projects/cpp/graph-algorithms/) | [Adjacency matrices, degree analysis and shortest paths](https://github.com/LevelSixty8/procedural-level-map-generator/blob/main/projects/graph-algorithms.md) |
| Intermediate Representation Generator | [Student parser and notes](projects/cpp/intermediate-representation/) | [Parsing, instruction generation and control flow](https://github.com/LevelSixty8/procedural-level-map-generator/blob/main/projects/intermediate-representation.md) |
| Polynomial Processor | [Student parser and notes](projects/cpp/polynomial-processor/) | [Expression parsing, semantic validation and evaluation](https://github.com/LevelSixty8/procedural-level-map-generator/blob/main/projects/polynomial-processor.md) |

All three original implementations compiled during portfolio review. Graph Algorithms is independently runnable; the two language-processing projects are source-review samples validated against their private course frameworks.

## Independent Development: Directive Zero

**C# · Unity · Event-driven instrumentation · Netcode for GameObjects**

Selected systems from the Unity multiplayer prototype support the development experience described on my résumé. The full project and its unpublished assets remain private.

- [Movement telemetry](projects/movement-telemetry.md) — observational instrumentation for simulated movement, with original telemetry and locomotion source and historical diagnostic evidence.
- [Server-authoritative per-player rewards](projects/networked-rewards.md) — independent replicated state, generation-scoped claim protection and a transaction rollback path, with historical host/client validation.
- [Selected Unity implementation source](projects/directive-zero/) — four original C# components and a focused transaction excerpt.

The published Unity files are source samples, not a standalone build or a claim of newly executed runtime tests.

## Explore by Engineering Role

### Software Engineering and Full-Stack

- [Procedural map C# backend](https://github.com/LevelSixty8/procedural-level-map-generator/blob/c9e456b02ea94e00a30e521cdd2477480a819e93/ConsoleApp/Program.cs) and [JavaScript viewer](https://github.com/LevelSixty8/procedural-level-map-generator/blob/c9e456b02ea94e00a30e521cdd2477480a819e93/ConsoleApp/Viewer/map.js)
- [WCF and REST service applications](#academic-service-development)
- [C++ implementation projects](#c-algorithms-and-language-processing)

### Software Testing and Quality Assurance

- [Procedural map acceptance checks](https://github.com/LevelSixty8/procedural-level-map-generator/blob/c9e456b02ea94e00a30e521cdd2477480a819e93/ConsoleApp/Acceptance.cs) and [automated validation run](https://github.com/LevelSixty8/procedural-level-map-generator/actions/runs/50152141812)
- [Movement telemetry and reproducible diagnosis](projects/movement-telemetry.md)
- [.NET build verification and historical functional evidence](projects/wcf-client-service.md)
- [C++ source and validation examples](#c-algorithms-and-language-processing)

### Gameplay Programming

- [Procedural generation and replay](https://github.com/LevelSixty8/procedural-level-map-generator)
- [Unity movement instrumentation and multiplayer reward state](projects/directive-zero/)

[GitHub profile](https://github.com/LevelSixty8)
