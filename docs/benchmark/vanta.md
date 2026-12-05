# Vanta

As of 2026-12-03. Sources: [vanta.com/features](https://www.vanta.com/features), [vanta.com/products/iso-27001](https://www.vanta.com/products/iso-27001), [Vanta Review 2026 — UprootSecurity](https://www.uprootsecurity.com/blog/vanta-review).

## Problem & audience
Vanta automates the evidence-collection and continuous-monitoring grind behind compliance audits (SOC 2, ISO 27001, HIPAA, etc.) so a company can get and stay certified without a dedicated compliance team. It explicitly segments its offering by company stage: **startups** ("automate compliance so you can keep building"), **mid-market**, and **enterprise**. It is the most startup-associated name in this category — often the first tool a seed-stage SaaS/fintech buys when a customer or investor asks for SOC 2.

## Frameworks supported
35+ frameworks as of late 2026, including SOC 2, ISO 27001, ISO 42001, HIPAA, GDPR, **PCI DSS**, HITRUST, CMMC, FedRAMP, NIST AI RMF, plus a custom-framework builder. Controls map across frameworks so evidence gathered once satisfies overlapping requirements in several standards.

## Key features
- **Continuous monitoring/integrations**: connects to cloud, identity, HR, and dev-tool systems; tests controls continuously and flags failures in near real time.
- **Evidence collection**: automated screenshotting/logging of control state for auditors; Vanta says it automates up to ~90% of evidence gathering.
- **Policy templates**: pre-built security policy library with centralized versioning and automated employee acknowledgment tracking.
- **Risk register**: scenario-library-driven risk assessments with likelihood/impact scoring and control linkage.
- **Vendor risk management**: automated vendor security-review workflows and vendor control assessment.
- **Trust Center**: a public or gated page that shows live compliance posture to prospects/customers — a sales-enablement feature built on top of the compliance data.
- **Employee lifecycle**: onboarding/offboarding and security-training tracking tied to access.
- **In-platform auditor collaboration**: auditors can review evidence and respond to requests inside Vanta instead of over email.

## MIS 540 links
- Continuous control testing + evidence → Week 6 (baselines/tailoring, control verification) and Week 5 (security operations).
- Employee onboarding/offboarding, training → Week 2 (personnel security).
- Vendor risk management → Week 6 (3 control types — mostly administrative/procurement controls) and general risk-management (Ch. 4).
- Risk register with scenario library → Week 4 (NIST IR 8286 risk register, likelihood × impact).
- Access reviews → Week 5 (least privilege, periodic access review against privilege creep).
- Framework cross-mapping → Weeks 7–8 (ISO 27001 Annex A and multi-framework mapping).

## Pricing
Not public as a flat rate; third-party reviews report custom quotes typically starting in the five-figure range per year depending on headcount and number of frameworks. No official published price list found.

## Strengths
- Broadest framework catalog of the group (35+) and strong cross-framework control mapping, which is directly relevant to this project's compliance-mapping goal.
- Widely regarded as the easiest onboarding experience for a first-time SOC 2 program — good "golden path" reference for UX.
- Trust Center is a clean example of turning internal compliance data into an external-facing trust artifact.

## Limits
- Pricing opacity makes it hard for a true pre-seed startup to self-serve/budget without talking to sales.
- Automation covers evidence gathering, not the judgment calls (risk appetite, control design) — a company still needs security expertise to interpret results, which is exactly the gap this study project targets.
- Heavier than a 2–5 person startup may need; the "mid-market/enterprise" tiers suggest the product scales up faster than it scales down.

## Idea for the study project
Borrow the **Trust Center** concept but inverted for learning purposes: after the assessment, generate a single shareable "Readiness Summary" page (PDF export, per the MVP's export feature) that shows score-by-NIST-CSF-function and top gaps — i.e., the simplest possible trust-center analog, static rather than live/continuously monitored.
