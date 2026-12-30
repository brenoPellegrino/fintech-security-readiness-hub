# Threat Model — Hub Infrastructure, Supply Chain, and Deployment Surface

**Course link:** Week 5 — security operations, CVE and dependency management, MITRE ATT&CK; Week 6 —
laws & compliance, asset security, the three control types; Week 4 — BCP/DRP and NIST IR 8286A
(exposure = likelihood x impact, residual risk).
**Scope — relationship to the other two threat models:** this document covers the **infrastructure,
supply-chain, and deployment surface** of the Fintech Security Readiness Hub itself — a deliberately
different, complementary angle from `docs/threat-models/login-mfa.md` (the hub's own authentication/
session surface) and `docs/threat-models/payment-processing.md` (a teaching artifact modeling a
*sample fintech customer's* payment flow, not the hub). Together the three documents satisfy roadmap
Phase 6's "threat model of the Hub itself" (`docs/PROJECT_BRIEF.md` section 6): login-mfa covers the
per-user-session path in; this document covers everything that has to be true *before* a user session
can exist at all — the deployed app's own code, config, data files, dependencies, and pipeline. Per
`CLAUDE.md`'s "security by design — the app must practice what it teaches," this is the hub's own
app-security surface, not a risk-register row about a user company's infrastructure posture (that is
`RISK-INF-01`/`RISK-INF-02`/`RISK-INF-03` and `RISK-DEV-01`/`RISK-DEV-02` in `data/risks/*.yaml`). This
document reuses those same control IDs (`INF-01`..`INF-05`, `DEV-01`..`DEV-05`) where the same
real-world control applies to both the generic risk-register row and this hub's own concrete
architecture.
**MITRE ATT&CK version verified against:** Enterprise **v20.2 (released 23 December 2026)**, checked
live against `attack.mitre.org/resources/versions/` and the `mitre-attack/attack-stix-data` GitHub
index on 2026-12-30. Note this is one point release newer than the "v20 (October 13, 2026)" baseline
cited in `login-mfa.md` and `payment-processing.md` — v20.2 (23 Dec 2026) postdates v20.1 (5 Nov 2026)
and v20.0 (13 Oct 2026); all technique/tactic IDs used below were re-checked against the current
taxonomy rather than assumed stable, and none of v20.1/v20.2's incremental changes affected the IDs
used in this document (TA0005 Stealth, TA0112 Defense Impairment, and the technique IDs below all
remain unchanged from the v20.0 baseline). Exact *content* changes introduced in v20.1/v20.2 (e.g.,
new AI-agent-related techniques) were not exhaustively diffed against this document's scope —
marked `TODO-verify` if a future revision needs to re-check whether any new technique is a closer fit.

---

## 1. Scope: actors, assets, trust boundaries, data flow

### 1.1 Actors

- **Developer (Breno, solo maintainer)** — writes code, manages secrets locally via .NET User Secrets,
  commits to the Git repository, and deploys.
- **GitHub (source control + planned CI host)** — holds the repository, including `data/controls/*.yaml`
  and `data/risks/*.yaml` as versioned source-of-truth files.
- **NuGet / npm package registries** — upstream supply chain for every third-party dependency
  (MudBlazor, YamlDotNet, EF Core, Npgsql, ASP.NET Core Identity packages).
- **Local Docker host (current dev environment)** — runs the `securityhub-postgres` PostgreSQL 17
  container defined in `docker-compose.yml`.
- **Azure App Service (planned, not yet provisioned)** — the free-tier-or-similar hosting target named
  in `docs/PROJECT_BRIEF.md` section 5; **not yet live**, so several rows below are explicitly rated as
  forward-looking / pre-deployment risk rather than an active finding.
- **The Blazor Web App process itself** — a single ASP.NET Core process (Interactive Server render
  mode) holding in-memory SignalR circuit state for every connected browser, plus two in-process
  singletons (`ControlLibrary`, `RiskLibrary`) loaded once at startup from the YAML files shipped inside
  the deployed app's own output directory.
- **Attacker (external)** — opportunistic scanner, organized-crime actor seeking a pivot point,
  credential-stuffing bot (covered primarily in `login-mfa.md`, referenced here only where it touches
  infrastructure rather than the login form itself).
- **Attacker (supply chain)** — a threat actor who compromises an upstream NuGet/npm package (or its
  maintainer account) rather than attacking the hub directly — the "attacker never touches the hub's own
  infrastructure, the hub pulls the attack in itself via `dotnet restore`/`npm install`" pattern.

### 1.2 Assets and CISSP Ch. 5 data classification

| Asset | Classification | Why |
|---|---|---|
| PostgreSQL connection string / credentials (`DefaultConnection`) | Confidential | Direct credential material; compromise grants full read/write over every table in the database, including Identity's password hashes and MFA secrets. |
| `data/controls/*.yaml` and `data/risks/*.yaml` files (as deployed, inside the app's own output directory) | Private-to-Sensitive (context-dependent — see note) | These files are not personal data, but they are the **literal source of truth that computes every score, every risk-register exposure value, and every control mapping the app displays**. A silently corrupted or attacker-edited copy is an *integrity* asset, not a confidentiality one — classified here primarily for the integrity dimension of the CIA triad rather than for secrecy, since the un-tampered content is also published openly in the Git repository (Public by disclosure, but Sensitive by reliance — the app's own correctness depends on this file being unaltered between repo and running process). |
| `appsettings.json` (committed to the repo, contains a literal placeholder password string `CHANGE_ME_SET_VIA_USER_SECRETS` in the connection string) | Private (as committed) / would become Confidential if a real secret were ever substituted in place of the placeholder | Currently a non-exploitable placeholder, not a live credential — flagged as a **live configuration-hygiene observation**, not a breach, because the pattern (a connection-string template with a password field inside a file that's normally committed) is exactly the shape that becomes Confidential the moment someone "temporarily" hardcodes a real value during a deploy and forgets to revert it. |
| NuGet/npm package cache and lock metadata (dependency tree, including YamlDotNet 18.1.1) | Private | Reveals the exact dependency versions in use — useful reconnaissance for an attacker targeting a known CVE in a specific version. |
| Source code in the GitHub repository | Private | Not secret by design (portfolio piece, intended to be shown), but still the asset that, if tampered with via a compromised GitHub account or a malicious merged PR, directly becomes the next production deployment. |
| SignalR circuit state in server memory (Interactive Server render mode) | Private-to-Sensitive, per-session | Holds the live view-model for whatever page a logged-in user is on, including transient state like an in-progress assessment answer — classified consistently with the per-asset table in `login-mfa.md` for session-level data. |
| EF Core migration scripts / schema | Private | Reveals the exact database structure, which narrows reconnaissance for a future SQL-injection or credential-based attack. |
| Docker Compose file and `.env` (POSTGRES_PASSWORD) | Confidential (the `.env` itself) / Public (the compose file, which the project correctly keeps secret-free via `${POSTGRES_PASSWORD:?...}` indirection) | The compose file requires the password to be supplied externally and fails loudly if it is missing — correct pattern; the actual `.env` holding the real value is Confidential and is `.gitignore`-excluded (`*.env` is listed). |

### 1.3 Trust boundaries

1. **Upstream package registry ↔ build process** — the supply-chain trust boundary where `dotnet
   restore`/`npm install` pulls NuGet/npm packages into the build; this is the boundary a compromised or
   vulnerable dependency (e.g., the YamlDotNet finding below) crosses without any network attack against
   the hub itself.
2. **Git repository ↔ deployed application output directory** — the boundary the `data/controls/*.yaml`
   and `data/risks/*.yaml` files cross at publish time (per the `<Content Include>` directives in
   `src/SecurityHub.Web/SecurityHub.Web.csproj`, which copy these files from the repo root into the
   app's own output/publish directory). A file edited *after* this copy step, directly on a deployed
   host's filesystem, bypasses Git history and code review entirely.
3. **Application process ↔ PostgreSQL** — the same data-layer trust boundary described in
   `login-mfa.md` section 1.3, revisited here from the credential-handling/connection-string angle
   rather than the session/Identity-table angle.
4. **Developer workstation / CI (none configured yet) ↔ deployment target** — the boundary across which
   a build artifact becomes a running production instance; currently manual (local `dotnet publish` or
   equivalent), since no `.github/workflows/` CI pipeline exists in this repository as of this writing
   (confirmed by direct inspection — see section 2, row 7).
5. **Local Docker host ↔ future Azure App Service** — a boundary that does not fully exist yet; the
   brief's "Azure App Service free tier or similar" target is a planned decision (`docs/PROJECT_BRIEF.md`
   section 8 lists "Hosting choice" as still open), so today the hub's only running instance is the
   developer's own local Docker Postgres container plus a locally run Blazor process — rated accordingly
   below as a smaller current attack surface than the brief's eventual target architecture.

### 1.4 Data flow (Mermaid)

```mermaid
flowchart TB
    subgraph Upstream["Upstream supply chain (untrusted by default)"]
        NUGET[NuGet registry]
        NPM[npm registry]
        ATT_SC[Attacker: malicious/compromised package or maintainer account]
    end

    subgraph Repo["GitHub repository (source of truth)"]
        SRC[Source code: src/, tests/]
        YAML[(data/controls/*.yaml, data/risks/*.yaml)]
        APPSETTINGS[appsettings.json - placeholder connection string]
        NOCICD[No .github/workflows/ present - confirmed gap]
    end

    subgraph TB1["Trust boundary 1: Upstream to Build"]
        RESTORE[dotnet restore / npm install]
    end

    subgraph Build["Build / publish process (manual today, no CI)"]
        CSPROJ[csproj Content Include copies YAML into output dir]
        PUBLISH[dotnet publish artifact]
    end

    subgraph TB2["Trust boundary 2: Repo+Build to Deployed app"]
        DEPLOY[Deployment step - manual, local or future Azure]
    end

    subgraph Runtime["Deployed Blazor Web App process (Interactive Server)"]
        SINGLETONS["In-memory singletons:\nControlLibrary, RiskLibrary\n(loaded once at startup from disk)"]
        CIRCUITS[SignalR circuit state per connected user]
        EFCORE[EF Core data access layer]
        ATT_FS[Attacker: direct filesystem write to deployed YAML - requires host compromise]
    end

    subgraph TB3["Trust boundary 3: App to Data"]
        CONNSTR[Connection string - DefaultConnection]
    end

    subgraph DB["PostgreSQL - securityhub-postgres container today, Azure-hosted later"]
        PGDATA[(Identity tables, CompanyProfile, AssessmentResponse, Risk/POA&M data)]
    end

    NUGET --> RESTORE
    NPM --> RESTORE
    ATT_SC -.->|"Compromised package version (e.g. YamlDotNet CVE)"| RESTORE
    RESTORE --> Build
    SRC --> CSPROJ
    YAML -->|"1 Copied at build time"| CSPROJ --> PUBLISH
    APPSETTINGS -->|"2 Placeholder password string, committed"| PUBLISH
    PUBLISH --> DEPLOY --> Runtime
    DEPLOY -.->|"No CI gate: no automated dependency/secret scan before this step"| NOCICD
    SINGLETONS -->|"3 Loaded once at startup from on-disk YAML"| ATT_FS
    ATT_FS -.->|"4 Tamper with deployed YAML after publish (bypasses Git/review)"| SINGLETONS
    Runtime -->|"5 Query/write"| CONNSTR --> PGDATA
    CIRCUITS -->|"Reads scores computed from"| SINGLETONS
```

---

## 2. STRIDE per element + MITRE ATT&CK mapping + threat actors + ratings + controls

Same 1–5 Likelihood/Impact scale and `Exposure = Likelihood x Impact` formula as
`docs/risk-register-design.md` and the other two threat models in this directory, applied as
architecture-level inherent ratings for the hub's *own* infrastructure (no assessment-answer
adjustment — these assume only the controls explicitly marked "implemented" in the Controls column).

| # | Element / Threat | STRIDE | ATT&CK (tactic → technique) | Threat actor(s) | Likelihood | Impact | Exposure | Controls (type / function) | Residual risk |
|---|---|---|---|---|---|---|---|---|---|
| 1 | Tampering with the deployed `data/controls/*.yaml` / `data/risks/*.yaml` files at rest (an attacker with host/filesystem access edits a weight, a mapping, or an exposure-driving field directly on the deployed instance, bypassing Git and code review) | Tampering | TA0040 Impact → T1565 Data Manipulation (T1565.001 Stored Data Manipulation) | Malicious insider with deploy/host access; organized crime/APT that has already achieved a separate foothold (this risk **compounds** any other successful compromise rather than being an independent initial-access vector — the same pattern `RISK-INF-03`'s source note describes for missing logging) | 2 | 4 | 8 | **Technical/Preventive**: these files are build-time `Content Include` artifacts copied from the Git-tracked repo root, not a runtime-editable admin feature — there is no in-app "edit control library" UI surface, which removes the most likely tampering path by design. **Technical/Detective**: file-integrity monitoring on the deployed output directory is **not yet implemented** (no checksum/hash verification at app startup comparing the loaded YAML against a known-good value) — flagged as a real gap, not hypothetical. **Administrative/Preventive**: `DEV-03`-equivalent code review required for any change to these files before merge (current repo workflow, no automated CI gate enforcing it yet per row 7 below). | Medium — the attack path requires host-level or deploy-pipeline access first (not internet-reachable on its own), but there is currently no automated detection if that access is ever obtained; a corrupted risk-register weight could silently under-report a company's exposure, which is a direct integrity hit to the app's entire reason for existing. |
| 2 | Compromised or vulnerable upstream NuGet/npm dependency — **confirmed live finding**: YamlDotNet 18.1.1 (the exact version pinned in `src/SecurityHub.Core/SecurityHub.Core.csproj`) is affected by **CVE-2026-142212** / GHSA-r5w3-c3gf-w53h, an uncontrolled-recursion flaw in `YamlSequenceNode`/`YamlMappingNode.GetHashCode()` triggerable by a self-aliasing anchored sequence used as a mapping key, causing an uncatchable `StackOverflowException` that terminates the hosting process (CVSS 8.7/High); fixed in YamlDotNet 18.1.2 | Tampering, DenialOfService | TA0001 Initial Access → T1195 Supply Chain Compromise (T1195.001 Compromise Software Dependencies and Development Tools) — for the general upstream-compromise class; the specific confirmed YamlDotNet issue is itself an unpatched-known-vulnerability finding rather than an observed active compromise, closest to **TA0040 Impact → T1499 Endpoint Denial of Service** in its concrete effect (process crash) if triggered | Opportunistic attacker (mass-scans for known-CVE'd versions of popular packages); organized crime/APT (supply-chain compromise of a widely used NuGet package, same framing as `RISK-DEV-02`'s source note about this project's own MudBlazor/EF Core dependency surface) | 3 | 3 | 9 | **Technical/Preventive (not yet executed)**: upgrade YamlDotNet from 18.1.1 to 18.1.2 or later — straightforward remediation, no breaking API change expected for this app's read-only deserialization use case (`TODO-verify` against the actual `ControlLibrary`/`RiskLibrary` deserialization calls before merging the bump, to confirm no behavioral dependency on the vulnerable code path). **Technical/Detective**: `DEV-02`-equivalent `dotnet list package --vulnerable --include-transitive` — this is the exact command that surfaces this finding, confirmed by direct local use for this document, but it is **not yet wired into CI** (see row 7) so it currently only runs when a developer remembers to run it manually. | Medium — low realistic likelihood of a crafted-YAML attack reaching this app specifically today (the YAML files loaded are the hub's own trusted repo files, not user-uploaded YAML), but the finding is real, current, and trivially fixable, so the residual risk is rated on "known-vulnerable dependency left unpatched" rather than on live exploitability against this specific app's current inputs. |
| 3 | Database credential / connection-string exposure (the `DefaultConnection` string, or the `POSTGRES_PASSWORD` it depends on, leaks via a committed file, a log line, an error page, or an insecure deployment config) | InformationDisclosure, ElevationOfPrivilege | TA0006 Credential Access → T1552 Unsecured Credentials (T1552.001 Credentials In Files) | Opportunistic attacker (automated GitHub secret-scanning bots, same pattern as `RISK-DEV-01`); malicious insider | 2 | 5 | 10 | **Technical/Preventive**: `appsettings.Development.json` and `secrets.json` are correctly `.gitignore`-excluded; `.NET User Secrets` (`UserSecretsId` present in `SecurityHub.Web.csproj`) keeps the real local development connection string out of any committed file; `docker-compose.yml` requires `POSTGRES_PASSWORD` via `${POSTGRES_PASSWORD:?Set POSTGRES_PASSWORD in your .env file, never commit it}` indirection rather than a hardcoded value, and `.env` is `.gitignore`-excluded — all consistent with `CLAUDE.md`'s "secrets only in environment/secret store, never in the repo." **Observed gap, not yet a breach**: the *committed* `appsettings.json` still contains a literal connection-string template with the password field populated by the placeholder string `CHANGE_ME_SET_VIA_USER_SECRETS` (see exact string in `appsettings.json`), which is safe today only because it is a non-functional placeholder; this pattern is worth hardening before a real production deploy by removing the password field from the committed template entirely and relying solely on environment-injected configuration (e.g., Azure App Service connection-string application settings) rather than a same-shaped placeholder a future developer could mistakenly overwrite in place. **Technical/Preventive (planned)**: Azure Key Vault or App Service connection-string application settings for the eventual production target, consistent with `docs/PROJECT_BRIEF.md`'s planned hosting choice. | Medium — no live secret has leaked (the placeholder is inert), but the *shape* of the risk is present in the committed file today, and GLBA/NYDFS-grade credential-handling hygiene for a fintech-adjacent tool should not rely on a developer remembering not to paste a real password into a template that looks exactly like where one goes. |
| 4 | No CI-based dependency scanning, secret scanning, or automated test gate before a change reaches a deployable build — **confirmed gap**: `.github/workflows/` does not exist in this repository as of this writing (direct filesystem check), despite `CLAUDE.md` describing "dependency scanning in CI (`dotnet list package --vulnerable --include-transitive`, `npm audit`, Dependabot)" and `docs/PROJECT_BRIEF.md` section 5 listing "CI: GitHub Actions with build, tests, dependency scanning, secret scanning" as the intended architecture | Tampering (of the "unreviewed/unscanned change reaches production" kind describedin `RISK-DEV-02`), Repudiation (no automated build/test record exists for any given commit) | Not a single adversary technique — this is a **control-gap/process finding**, same reasoning `login-mfa.md` row 6 and `docs/threat-library-design.md` section 1.2 use for governance gaps that enable, rather than directly execute, an attack; the closest ATT&CK framing is that this gap is what makes row 2 (T1195 Supply Chain Compromise) and row 1 (T1565 Data Manipulation) *easier to miss*, rather than being its own technique | N/A — this is an enabling condition, not an actor-driven threat on its own | 5 | 3 | 15 | **Technical/Preventive (not yet implemented — the single largest concrete gap this document identifies)**: add a `.github/workflows/ci.yml` running, at minimum, `dotnet build`, `dotnet test` (xUnit/bUnit per `CLAUDE.md`'s tech stack), `dotnet list package --vulnerable --include-transitive` (fails the build on a finding like row 2's YamlDotNet CVE), `npm audit` for any front-end/MudBlazor-adjacent JS tooling, and a secret-scanning step (GitHub's native secret scanning, or `gitleaks` in-workflow) gated on every PR to `main`. **Administrative/Preventive**: enable Dependabot (GitHub-native, zero-infrastructure, directly addresses row 2's class of finding going forward) and branch-protection requiring the above checks to pass before merge — this also directly satisfies `DEV-02` and `DEV-03`'s own evidence-example bullets ("Dependabot or equivalent enabled," "GitHub branch protection rule requiring at least 1 approving review"), which this hub's own control library already defines as the standard it holds a *user company* to. | **High until remediated — this is the top-priority finding in this document.** Every other technical control in this table (the YamlDotNet bump, secret hygiene, YAML-tampering detection) is far more effectively enforced continuously by a CI gate than by developer memory alone; the absence of this pipeline is itself the reason row 2's known CVE was only caught by this threat-modeling exercise rather than by an automated build failure. |
| 5 | Denial of service against the single Blazor Server process via SignalR circuit exhaustion (opening many concurrent circuits/connections to exhaust server memory or connection limits — distinct from the login-endpoint-specific DoS already covered in `login-mfa.md` row 7) | DenialOfService | TA0040 Impact → T1499 Endpoint Denial of Service | Opportunistic attacker; organized crime (as a smokescreen, same pattern as `login-mfa.md` row 7) | 2 | 3 | 6 | **Technical/Preventive**: ASP.NET Core SignalR per-connection/circuit limits and timeouts (framework default behavior); hosting-platform-level connection throttling once deployed to Azure App Service (not yet configured, since the hosting target itself is not yet provisioned per section 1.3 above). **Technical/Detective**: no circuit-count/memory alerting configured yet — flagged as a forward-looking gap rather than an active one, since there is no production deployment yet to monitor. | Low — same low-likelihood reasoning as `login-mfa.md` row 7 (limited attacker incentive against a seed-stage study/demo app), compounded by the fact that the Interactive Server architecture concentrates all session state server-side by design, which is precisely what makes circuit exhaustion the correct DoS vector to consider for *this* rendering mode (as opposed to a WASM app, where this specific vector would not apply). |
| 6 | Over-privileged database account — the app's own Postgres role/user is granted broader rights than EF Core actually needs (e.g., superuser or database-owner rights instead of scoped DML/DDL-for-migrations-only rights), so a SQL-injection or credential leak elsewhere escalates further than necessary | ElevationOfPrivilege | TA0004 Privilege Escalation → T1078 Valid Accounts (T1078.003 Local Accounts, as the closest sub-technique for an on-host/self-managed database account as opposed to a cloud-IAM-issued one) | Malicious insider; organized crime/APT pivoting from an already-compromised credential (row 3) | 2 | 4 | 8 | **Technical/Preventive**: scope the application's own PostgreSQL role to only the privileges EF Core migrations and runtime queries actually need, rather than reusing the `securityhub` superuser-equivalent role defined in `docker-compose.yml` for local development as-is in a future production deployment — `TODO-verify` the exact role/grant configuration intended for the Azure-hosted target, since this is not yet specified in `docs/PROJECT_BRIEF.md` or `Program.cs`. **Technical/Preventive**: parameterized queries throughout (EF Core's default LINQ-to-SQL translation already satisfies this per `CLAUDE.md`'s OWASP Top 10 requirement), which closes the most common path (SQL injection) that would make this privilege boundary matter in practice. | Medium — the current local-dev Docker role is appropriately scoped for a single-database, single-app development setup, but the same role design has not yet been explicitly re-evaluated for a shared or production-grade Postgres instance (e.g., Azure Database for PostgreSQL), which is exactly the kind of "worked fine in dev, over-permissioned in prod" gap that is easy to miss without a documented decision. |
| 7 | Source-control account takeover (the developer's own GitHub account is phished or credential-stuffed) leading to a malicious commit/merge directly into `main`, including a tampered `data/*.yaml` file (row 1) or a reintroduced secret | Spoofing, Tampering | TA0001 Initial Access → T1566 Phishing; TA0004 Privilege Escalation / TA0003 Persistence → T1078 Valid Accounts | Fraud ring; organized crime; opportunistic attacker (credential-stuffing against a reused password) | 2 | 5 | 10 | **Technical/Preventive**: MFA on the GitHub account itself (platform-level control, outside this repo's own code but a prerequisite for every other control in this table to mean anything — if `main` can be pushed to directly by a compromised single-maintainer account, no in-repo control helps). **Administrative/Preventive**: branch protection on `main` requiring PR review even for the repository owner, where supported by the hosting plan, as a structural check against "the only account with push access is also the only account that could be phished." **Technical/Detective (not yet implemented)**: GitHub's own sign-in/security-log alerting for new-device logins. | Medium — this is a single-maintainer-project structural risk shared by almost any solo portfolio project; the mitigations above are standard and low-cost, but as a solo project there is no second human reviewer to catch a malicious-looking self-approved merge, which is the same "compensating control for small teams" tension `DEV-03`'s own evidence examples explicitly name for exactly this scenario. |

---

## 3. Residual risk summary and open gaps

Ranked by exposure, the items this document recommends carrying into the hub's own security backlog
(tracked in `docs/security-decisions.md` per `CLAUDE.md`'s "document every security decision" rule,
not the user-facing risk register, consistent with how `login-mfa.md` section 3 handles its own
hub-specific gaps):

1. **Row 4 (no CI-based dependency/secret scanning), exposure 15 — the top-priority finding in this
   document. REMEDIATED 2026-12-30** (`docs/security-decisions.md` entries 5-6): added
   `.github/workflows/ci.yml` (build + `dotnet test` on every PR/push to `main`, plus a
   `dotnet list package --vulnerable --include-transitive` scan surfaced as a job-summary warning) and
   `.github/dependabot.yml` (weekly NuGet + GitHub Actions update PRs — the exact mechanism that would
   have opened a PR for the YamlDotNet 18.1.1 → 18.1.2 fix in row 2 automatically). Both are free for
   this public repository, consistent with the project's no-hosting-spend constraint. The vulnerability
   scan is intentionally non-blocking rather than hard-failing (see security-decisions.md entry 6):
   several current findings are in not-yet-patched Microsoft/.NET 10 framework packages with no fix
   available, and failing CI on an unfixable finding trains everyone to ignore red CI. Confirmed via the
   GitHub API (`repos/.../security_and_analysis`): secret scanning and push protection were already
   enabled by default for this public repo; Dependabot vulnerability alerts and automated security
   fixes were explicitly enabled on 2026-12-30 (both were off by default and required an opt-in API
   call). All four protections — CI build/test gate, Dependabot version-update PRs, Dependabot security
   fixes, and secret scanning/push protection — are now active at zero cost.
2. **Row 2 (YamlDotNet 18.1.1 / CVE-2026-142212), exposure 9 — confirmed, current, and trivially
   fixable.** Verified live against the GitHub Security Advisory (GHSA-r5w3-c3gf-w53h): CVSS 8.7/High,
   uncontrolled recursion via `GetHashCode()` on a self-aliasing anchored YAML mapping key, causing an
   uncatchable `StackOverflowException`; fixed in 18.1.2. **Recommended next step:** bump
   `SecurityHub.Core.csproj`'s `YamlDotNet` package reference from `18.1.1` to `18.1.2` or later; low
   realistic exploitability today since this app only deserializes its own trusted repo-bundled YAML
   (not user-uploaded YAML), but "known-vulnerable dependency, patch available, not yet applied" is a
   finding on its own regardless of current exploitability, and is exactly the class of issue `DEV-02`
   exists to catch continuously rather than only when someone runs the command by hand, as happened here.
3. **Row 3 (database credential/connection-string exposure) and Row 7 (source-control account
   takeover), both exposure 10.** No live secret has leaked and no account compromise has occurred;
   both are rated on structural exposure (a placeholder-shaped password field in a committed file; a
   single-maintainer repo with no second reviewer) rather than an observed incident. **Recommended next
   step:** remove the password field from the committed `appsettings.json` template entirely ahead of
   any real production deploy, and enable MFA plus branch protection on the GitHub repository if not
   already active.
4. **Row 1 (tampering with deployed YAML control/risk libraries), exposure 8, and Row 6 (over-privileged
   database role), exposure 8.** Both are presently gated behind requiring host/deploy access first (not
   internet-reachable on their own), but both lack any automated detection today. **Recommended next
   step:** add a startup-time integrity check (hash comparison) for the loaded YAML files as a low-cost
   detective control, and document the intended production database role/grant design (currently
   `TODO-verify`, since no production Postgres target is provisioned yet) before the Azure hosting
   decision in `docs/PROJECT_BRIEF.md` section 8 is finalized.

Consistent with `login-mfa.md`'s framing of NIST IR 8286's residual-risk principle ("response reduces,
it does not eliminate"), rows 5 (SignalR circuit-exhaustion DoS) are accepted as low-priority at this
pre-production stage, since no production instance is yet internet-facing to attack. Rows 2, 3, and 4
are the three items in this document that are **live, current, and verifiable today** rather than
purely forward-looking — the other two threat models in this directory (`login-mfa.md`,
`payment-processing.md`) are architecture-level analyses of designs that are at least partially built;
this document's rows 2 and 4 are, by contrast, findings confirmed by directly running the relevant
command or checking the relevant directory during this threat-modeling pass itself.

---

## References

MITRE Corporation. (2026). *ATT&CK for Enterprise* (Version 20.2) [Data set]. The MITRE Corporation.
https://attack.mitre.org/

GitHub, Inc. (2026). *YamlDotNet uncontrolled recursion via self-aliasing anchored sequence used as a
mapping key* (GHSA-r5w3-c3gf-w53h / CVE-2026-142212) [Security advisory]. GitHub Advisory Database.
https://github.com/advisories/GHSA-r5w3-c3gf-w53h
