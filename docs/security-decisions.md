# Security Decisions Log

Record each security decision of the Hub here (like a lightweight ADR). This shows "security by design" in the portfolio.

| # | Date | Decision | Why (risk addressed) | Control type / function | MIS 540 link |
| --- | --- | --- | --- | --- | --- |
| 1 | YYYY-MM-DD | Example: secrets only in environment variables / Key Vault | Leaked keys in repos are a top cause of cloud breaches | Technical / Preventive | Week 5 – security operations |
| 2 | 2026-12-30 | Upgraded `YamlDotNet` 18.1.1 → 18.1.2 in `SecurityHub.Core.csproj` | `docs/threat-models/hub-infrastructure.md` row 2: 18.1.1 has a confirmed high-severity (CVSS 8.7) uncontrolled-recursion DoS (CVE-2026-142212 / GHSA-r5w3-c3gf-w53h) that crashes the process via an uncatchable `StackOverflowException`; this library deserializes the control/risk libraries the whole app's scoring depends on | Technical / Preventive | Week 5 – dependency/CVE management |
| 3 | 2026-12-30 | `/report/pdf` endpoint reconciles POA&M entries itself (`PoamReconciler.Reconcile`) instead of only reading already-persisted entries | Without this, the PDF report could silently omit open POA&M items for any user who answered the assessment but never opened the Risk Register page first (reconciliation previously only ran there) — a report is exactly the artifact that must not understate open risk | Technical / Preventive | Week 4 – NIST IR 8286 POA&M lifecycle |
| 4 | 2026-12-30 | PDF report generation uses QuestPDF under its free Community license (not a paid/Enterprise license) | This is a personal study/portfolio project, not a commercial product, so Community licensing terms apply; documented here so the licensing basis is traceable if the project's nature ever changes | Administrative / Preventive | Week 6 – laws & compliance (third-party licensing as a compliance surface) |
