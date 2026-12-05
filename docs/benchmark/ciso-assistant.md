# CISO Assistant (open-source)

As of 2026-12-04 (corrected repo link). Sources: [intuitem.com](https://intuitem.com/), [github.com/intuitem/ciso-assistant-community](https://github.com/intuitem/ciso-assistant-community) (official repo, AGPL v3, 4.7k stars), [Help Net Security — CISO Assistant](https://www.helpnetsecurity.com/2026/01/14/ciso-assistant-open-source-cybersecurity-management-grc/).

## Problem & audience
CISO Assistant (by French company intuitem) is a self-hosted, open-source GRC platform aimed at replacing spreadsheet-based risk/compliance tracking. Unlike the five commercial SaaS tools in this benchmark, it is not primarily a continuous-evidence-automation product — it's closer to a structured risk/compliance *system of record* with strong framework-mapping, usable by anyone from a solo security team to large enterprises (its case studies list Airbus, Thales, AXA, the French government and the UN, but the community edition is explicitly free for small organizations).

## Frameworks supported
Claims 200+ (one listing says 220+) global frameworks with automatic control mapping via **NIST OLIR** (Online Informative References) standards, including ISO 27001, **NIST CSF**, SOC 2, CIS Controls, **PCI DSS**, NIS2, DORA, GDPR, HIPAA, CMMC. 28 languages supported.

## Key features
- **Risk assessment**: methodology-agnostic risk workflows (not locked to one risk-scoring method), plus a dedicated **Cyber Risk Quantification (CRQ)** module with scenario modeling and **EBIOS RM** (a French five-workshop risk methodology) support.
- **Audit & compliance management**: multi-framework audit campaigns, evidence centralization, reuse of previous audits across frameworks, automatic cross-framework mapping, a "mapping explorer" UI, and Statement of Applicability (SoA) generation (directly relevant to ISO 27001 Annex A, Weeks 7–8).
- **Custom framework builder**: define your own control sets.
- **TPRM (vendor/third-party risk)**: provider compliance tracking.
- **Remediation tracking**: integrates with ticketing systems (e.g., Jira) — a real-world POA&M analog.
- **Business impact analysis & incident tracking**: BCP/DRP-adjacent features (Week 4 territory).
- **GDPR data-processing documentation** module.
- **REST API + integrations**: n8n, Kafka, MCP server; an AI chat mode (alpha) as of the current version (v3.15.9, April 2026).

## MIS 540 links
- NIST OLIR-based automatic mapping → directly models Week 6–8 control-mapping work (the single closest analog to what this project wants to build for PCI DSS/SOC 2/NIST CSF/ISO 27001 mappings).
- SoA generation → Week 7–8 (ISO 27001 Annex A, 93 controls across 4 themes).
- EBIOS RM / CRQ → Week 4 risk management, an alternative quantitative approach to the simple likelihood × impact model the Hub plans to use — worth citing as "there are more rigorous methods" even if the MVP stays simple.
- Remediation-ticket integration → Week 4 POA&M.
- BIA/incident tracking → Week 4 BCP/DRP.

## Pricing
**Community Edition: free, fully open-source** (self-hosted). **Pro Edition**: paid tier adding guaranteed data migration and professional support (price not public). No framework-count upsell like the commercial tools — this is the key structural difference.

## Strengths
- By far the most relevant architecture reference for this project: it is a framework-mapping and risk-register tool, not a device/cloud evidence-scanning tool, which is exactly this project's MVP shape (no real integrations, in-scope per the brief).
- Free and source-available — can actually be installed and inspected (not just read about), which the five commercial tools cannot.
- Methodology-agnostic risk engine and explicit NIST OLIR mapping standard are concrete, citable technical patterns rather than marketing claims.

## Limits
- No automated evidence collection/continuous monitoring — it's a documentation and mapping system, not a control-testing engine, so it doesn't address the "prove it's actually happening" half of compliance that Vanta/Drata/Secureframe/Sprinto/Thoropass all emphasize.
- Self-hosting is itself an operational/security burden for a tiny team — ironic given the audience, and worth noting as a real trade-off in the Hub's own market-context writing.
- Smaller company behind it (intuitem) than the VC-backed US players — longevity/support risk is harder to assess publicly.

## Idea for the study project
This is the one tool worth **installing and inspecting directly** (it's free and self-hostable) rather than only reading about — recommend a follow-up task to spin up CISO Assistant locally (`git clone https://github.com/intuitem/ciso-assistant-community`, then `docker compose up`) and compare the YAML files under `backend/library/libraries/` (e.g. `iso27001-2022.yaml`, `nist-csf-2.0.yaml`, `pci-dss-4.0.yaml`) against this project's planned `data/controls/` YAML schema before finalizing that schema in Phase 2.
