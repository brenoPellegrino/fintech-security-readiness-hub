# MIS540 Security Hub — Project Context

## Who I am
- Breno Dutra Pellegrino, MBA/MS student at Westcliff University, course **MIS 540 – Information Security** (Prof. Dr. Bilge Karabacak, Fall 2026 Session 2).
- Software developer (.NET / Node, Rider IDE, npm, NuGet). Owned a bistro for 10 years in Orlando, FL.
- I write in Portuguese or English (B2 level). Answer in the language I use. Explain concepts simply, then go deeper.

## What this project is
A **personal study project**, not a product. The goal is to **fix and apply MIS 540 knowledge** and build a **portfolio piece**.

**Fintech Security Readiness Hub** — a web app where an early-stage **U.S. fintech startup** (pre-seed / seed) can:
1. Describe its profile (payments, lending, wallet, investing; handles card data?; cloud provider; team size).
2. Answer a security assessment (~40 controls).
3. See a risk register, a threat model and a prioritized action plan.
4. See how each control maps to U.S. frameworks and regulations.

The idea: small companies often say "we are too small for security" — the hub shows where to start.

## Scope rules
- **U.S. focus**: PCI DSS 4.0.1, SOC 2 (AICPA Trust Services Criteria), NIST CSF 2.0, ISO/IEC 27001:2022, GLBA (FTC Safeguards Rule), NYDFS 23 NYCRR Part 500 (when relevant), state privacy and breach-notification laws.
- **Market benchmark** is part of the study: learn how tools like Vanta, Drata, Secureframe, Sprinto, Thoropass and open-source options work. We study them; we do not copy them.
- Every feature should connect to a course topic (see map below).
- Accuracy first: regulations and versions change. When a fact is about the current state (versions, deadlines, laws), verify it with a current source and cite it.

## Course map (topic → feature)
| Week | Topic | Feature in the hub |
| --- | --- | --- |
| 1 | ISMS, governance, CIA triad | Profile + governance questions |
| 2 | Personnel security, risk management | People controls (onboarding/offboarding, training) |
| 3 | Threats, vulnerabilities, exploits | Threat library for fintech |
| 4 | BCP/DRP, NIST IR 8286A (risk register, appetite/tolerance, POA&M) | Risk register, exposure = likelihood × impact, POA&M |
| 5 | Security operations, least privilege, CVE, MITRE ATT&CK | Access-control checks, dependency CVE check, ATT&CK mapping |
| 6 | Laws & compliance (Ch4), asset security (Ch5), 3 control types | Control classification (type × function), data classification, compliance mapping |
| 7–8 | ISO standards | ISO 27001 Annex A mapping (93 controls, 4 themes) |

## Control model (use everywhere)
- **Type**: Technical, Administrative, Physical.
- **Function**: Preventive, Detective, Corrective, Deterrent, Compensating (a control can have more than one).
- **Mappings**: PCI DSS req., SOC 2 criterion, NIST CSF 2.0 subcategory, ISO 27001 Annex A control, MITRE ATT&CK mitigation/technique.

## Tech stack (decided)
- **.NET 10 (LTS)**, C#, one solution.
- **Blazor Web App** (ASP.NET Core) with **Interactive Server** render mode for the MVP — business logic, secrets and data access stay on the server.
  - If a part ever uses WebAssembly: remember all WASM code is downloaded to the browser — never put secrets or authorization logic there.
- Authentication: ASP.NET Core Identity with MFA (TOTP); policy-based authorization.
- Data: EF Core + PostgreSQL.
- UI components: **MudBlazor** (DataGrid for the risk register, Stepper for the assessment, Charts for scores, Dialogs). Track it as a dependency in vulnerability scans.
- Tests: xUnit (+ bUnit for Blazor components).
- Deploy: Azure App Service free tier or similar.
- IDE: JetBrains Rider.

## Security by design (the app must practice what it teaches)
- Authentication with MFA; role-based access with least privilege; audit log of sensitive actions.
- Secrets only in environment/secret store, never in the repo.
- Encryption in transit (TLS) and at rest.
- Dependency scanning in CI (`dotnet list package --vulnerable --include-transitive`, `npm audit`, Dependabot).
- Security headers, input validation, parameterized queries (OWASP Top 10).
- Document every security decision in `docs/security-decisions.md`.

## Academic integrity
This project is personal study. Agents here must **not** write graded MIS 540 assignments for me. For course assignments, help only with explanations, feedback and sources unless I say the rubric allows AI.

## Agents available (.claude/agents)
- `security-tutor` — explains MIS 540 concepts with examples and quizzes me.
- `compliance-mapper` — maps controls to PCI DSS, SOC 2, NIST CSF 2.0, ISO 27001, GLBA.
- `threat-modeler` — STRIDE + MITRE ATT&CK threat models for fintech features.
- `risk-analyst` — NIST IR 8286 risk register, exposure, ALE, POA&M.
- `secure-code-reviewer` — reviews .NET/Node code and configs for security issues.
- `market-benchmark-analyst` — researches compliance/security tools on the market.
