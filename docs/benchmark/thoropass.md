# Thoropass

As of 2026-12-03. Sources: [thoropass.com/platform](https://thoropass.com/platform/), [Thoropass Review 2026 — Sprinto](https://sprinto.com/blog/thoropass-review/), [Thoropass Pricing 2026 — CostBench](https://costbench.com/software/soc2-compliance/thoropass/).

## Problem & audience
Thoropass's key differentiator from the rest of this group is the **bundled platform-plus-audit model**: it is software *and* an audit firm in one vendor, with in-house auditors conducting the actual SOC 2/PCI/etc. audit inside the same platform used for evidence collection. It targets companies "getting started on their first framework" through to those maintaining mature programs, across SMB, mid-market and enterprise, in healthcare, SaaS and fintech.

## Frameworks supported
20+ frameworks: SOC 1, SOC 2, ISO 27001, ISO 42001, **PCI DSS**, HIPAA, HITRUST (e1/i1/r2), **NIST CSF 2.0**, GDPR, CMMC Level 1, NIS2, CIS Controls v8, plus emerging AI-governance standards.

## Key features
- **Connected audit model**: auditors work inside the same platform as the evidence/readiness tooling — removes the usual "export evidence, email it to an external auditor" handoff.
- **Risk register**: for evaluating and remediating risks linked to specific controls.
- **Smart Sort AI** (Jan 2026): converts evidence exports from *other* GRC tools into audit-ready format — notable because it signals vendor lock-in is a known pain point in this market and Thoropass is selling against it.
- **MCP server** (Jul 2026): lets a customer's own AI agents interact directly with Thoropass's audit lifecycle platform — an early, concrete example of agentic-AI integration in GRC tooling.
- **Data rooms / advanced reporting**: structured evidence sharing for auditors and stakeholders.

## MIS 540 links
- Connected/in-platform audit model → Week 6 (how audits/baselines get verified, the actual control-testing loop).
- NIST CSF 2.0 explicit support (one of the few in this set to name it directly, matching this project's own primary framework choice) → Weeks 4–5.
- Smart Sort AI (cross-tool evidence conversion) → a practical illustration of why this project's control library should use a portable format (YAML) rather than a proprietary schema, to avoid the same lock-in problem.

## Pricing
AWS Marketplace list price: **$8,700/year** for the compliance platform (first framework included) **+ $5,800/year** for the SOC 2 audit subscription (~$14,500/year combined, the only vendor in this set to publicly itemize platform vs. audit cost separately). Vendr-observed median contract ≈ $30,000/year; enterprise starts at $25,000/year custom-quoted. Extra frameworks ~$2,000 each.

## Strengths
- Only tool in the set with a transparent AWS Marketplace list price for both platform and audit — the clearest real pricing breakdown found in this research.
- Bundling platform + auditor addresses a real pain point (the "now go find an auditor" step after using Vanta/Drata/Secureframe) that the other four tools in this benchmark leave as a separate purchase.
- Explicit NIST CSF 2.0 naming aligns directly with this project's primary framework.

## Limits
- Audit bundling only matters once a company is actually audit-ready; a pre-seed startup using this study project is likely months away from needing an auditor at all.
- "Getting started on your first framework" messaging is broad — less startup-specific branding than Vanta/Sprinto, so may read as less tailored to a 2–5 person team.

## Idea for the study project
Nothing to automate here (out of scope — no real audits), but worth stating explicitly in the Hub's UI copy: frame the "prioritized action plan" output as *pre-audit readiness*, and note where a real audit/auditor engagement (Thoropass-style) would eventually be needed — reinforces the MVP's stated scope boundary ("no real audits").
