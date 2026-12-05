# Fintech Security Readiness Hub — Project Brief

**Type:** personal study + portfolio project (not a product)
**Course:** MIS 540 – Information Security, Westcliff University (Fall 2026)
**Author:** Breno Dutra Pellegrino
**Started:** December 2026

## 1. Problem
Early-stage fintech startups often think they are "too small" for security. But they hold financial data, depend on bank and processor partners, and are attractive to attackers. Partners and investors ask for security evidence (SOC 2, PCI DSS) early, and founders do not know where to start.

## 2. Goal
Build a web app that helps a U.S. pre-seed/seed fintech understand its security posture and **what to do first** — and, while building it, apply every major MIS 540 topic.

## 3. Learning goals
- Apply risk management (NIST IR 8286 series, CISSP Ch. 2–3) in code.
- Classify controls by type (technical, administrative, physical) and function (preventive, detective, corrective, deterrent, compensating).
- Map controls to PCI DSS 4.0.1, SOC 2, NIST CSF 2.0, ISO/IEC 27001:2022, GLBA Safeguards Rule.
- Threat modeling with STRIDE and MITRE ATT&CK.
- Build the app itself with security by design (OWASP, least privilege, logging).
- Study the market (Vanta, Drata, Secureframe, etc.) to understand professional GRC tools.

## 4. MVP scope
1. **Startup profile**: business model, handles card data?, cloud provider, team size, states served.
2. **Assessment**: ~40 controls in plain English, grouped by area (Governance, People, Access, Data, Infrastructure, Development, Vendors, Resilience).
3. **Results**:
   - Score by control type and by NIST CSF 2.0 function.
   - Risk register with exposure = likelihood × impact; appetite and tolerance.
   - Top 10 prioritized actions (impact vs effort vs cost).
   - Compliance view: which framework requirements are covered or missing.
4. **Threat library**: common fintech threats mapped to MITRE ATT&CK and to the controls that reduce them.
5. **Export**: PDF report + POA&M.

**Out of scope (MVP):** real integrations with cloud accounts, real audits, payments, multi-tenant billing.

## 5. Architecture
- .NET 10 (LTS) — Blazor Web App (Interactive Server render mode) + EF Core + PostgreSQL
- ASP.NET Core Identity with MFA; policy-based authorization (least privilege)
- UI: MudBlazor
- Control library in YAML/JSON (`data/controls/`), versioned in Git
- Deploy: Azure free tier or similar
- CI: GitHub Actions with build, tests, dependency scanning, secret scanning

## 6. Roadmap (suggested)
| Phase | Deliverable | Course link |
| --- | --- | --- |
| 0 | Repo setup, CI, security baseline, this brief | Week 6 (baselines, tailoring) |
| 1 | Market benchmark of 4–6 tools | Weeks 1, 6 |
| 2 | Control library v1 (40 controls with mappings) | Weeks 5, 6, 8 |
| 3 | Startup profile + assessment UI | Weeks 1–2 |
| 4 | Risk register + scoring + POA&M | Week 4 |
| 5 | Threat library (STRIDE + ATT&CK) | Weeks 3, 5 |
| 6 | Report export + threat model of the Hub itself | All |
| 7 | README for portfolio: security decisions, screenshots, lessons learned | — |

## 7. Folder structure (planned)
```
mis540_security_hub_project/
├── CLAUDE.md                 # context for Claude
├── .claude/agents/           # helper agents
├── docs/
│   ├── PROJECT_BRIEF.md
│   ├── security-decisions.md
│   ├── benchmark/
│   └── threat-models/
├── data/controls/            # control library (YAML)
├── src/
│   ├── SecurityHub.Web/      # Blazor Web App (UI + server)
│   ├── SecurityHub.Core/     # domain: controls, risk calculations
│   └── SecurityHub.Data/     # EF Core, PostgreSQL
└── tests/
    ├── SecurityHub.Core.Tests/   # xUnit (risk formulas!)
    └── SecurityHub.Web.Tests/    # bUnit
```

## 8. Open decisions
- [x] Stack: .NET 10 + Blazor Web App (decided Dec 3, 2026)
- [x] UI component library: MudBlazor (decided Dec 3, 2026)
- [x] Which 4–6 tools for the benchmark?: Vanta, Drata, Secureframe, Sprinto, Thoropass + CISO Assistant (open-source) — decided Dec 3, 2026, see `docs/benchmark/README.md`
- [ ] Hosting choice
