# Drata

As of 2026-12-03. Sources: [drata.com/platform](https://drata.com/platform), [Drata Review 2026 — Sprinto](https://sprinto.com/blog/honest-drata-review/), [Drata Pricing 2026 — ComplyJet](https://www.complyjet.com/blog/drata-pricing-plans).

## Problem & audience
Drata is a direct Vanta competitor: continuous compliance monitoring and evidence automation for companies pursuing SOC 2, ISO 27001 and similar certifications. It segments customers the same way Vanta does — **startups** ("launch trust fast and prove security early"), **growth-stage**, and **enterprise** — but its enterprise/"unified GRC" messaging is more pronounced, suggesting it leans slightly more upmarket than Vanta over time.

## Frameworks supported
Public marketing claims 30+ frameworks (reviews) while Drata's own site lists ~12+ by name: SOC 2, ISO 27001, ISO 42001, GDPR, HIPAA, **PCI DSS 4.0**, FedRAMP, CMMC 2.0, HITRUST, NIST 800-53, NIST CSF, NIST AI RMF, DORA, NIS 2, plus a custom-framework builder. (Discrepancy between the "30+" marketing figure and the shorter named list on the platform page is worth noting — not all frameworks get equal depth.)

## Key features
- **Trust Center**: "always-on trust portal" to share security posture externally — same concept as Vanta's.
- **Third-party/vendor risk management**: continuous vendor risk tracking, expanded with "Agentic AI for Vendor Risk Management" (launched Aug 2025).
- **Continuous monitoring**: 200+ integrations for automated evidence collection and real-time control-posture visibility.
- **Custom framework builder**: build or modify frameworks from scratch — useful if a company needs to map to something not in the standard catalog.
- **AI questionnaire assistant**: auto-drafts answers to customer security questionnaires from existing evidence.
- **User access reviews**: governance workflows for periodic access recertification.
- **AI Agent Governance** module (launched June 2026) — notable because it targets a newer risk category (governance over the company's own AI agents/tools), showing how these platforms track emerging regulatory themes (NIST AI RMF, EU AI Act) as fast as they appear.

## MIS 540 links
- Custom framework builder + cross-mapping → Weeks 6–8 (control classification, ISO 27001 Annex A mapping, tailoring baselines).
- Vendor risk management → Ch. 4 vendor/procurement risk, Week 4 risk register inputs.
- Access reviews → Week 5 least privilege / periodic review.
- AI Agent Governance module → an emerging extension of Week 3 (threats/vulnerabilities) into AI-specific risk, relevant if the Hub ever discusses AI tool usage by the fintech.

## Pricing
Not public as a list price, but third-party aggregation is more specific than most peers: ~$25,000/year platform fee + ~$7,500 per additional framework; SOC 2 starts around $32,500/year list price for up to 100 employees; typical range $7,500–$50,000/year; enterprise $25,000–$60,000/year for 5+ frameworks.

## Strengths
- Strong, well-documented vendor-risk and access-review tooling — more detail publicly available than most competitors, useful as a feature-design reference.
- Custom framework builder is a good model for how this project's `data/controls/` YAML library could let a user "compose" a framework view instead of hardcoding one.
- Clear evidence of staying current with regulation (DORA, NIS 2, AI RMF) — reinforces this project's "verify versions, don't rely on memory" rule.

## Limits
- List pricing (even third-party-estimated) is clearly out of reach for a true pre-seed/seed startup — reinforces the market gap this study project is probing ("too small for Vanta/Drata-tier tools").
- Framework count claims vary between marketing copy and the platform page — a caution for this project to always name *exact* frameworks rather than an inflated round number.

## Idea for the study project
Adopt Drata's **custom framework builder** concept in miniature: let the control library map many-to-many (one control → multiple framework requirements) stored in YAML, so the "Compliance view" in the MVP can show the same control satisfying PCI DSS, SOC 2 and NIST CSF simultaneously, rather than duplicating controls per framework.
