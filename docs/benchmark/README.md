# Market Benchmark — GRC / Compliance Automation Tools

Phase 1 of the project roadmap. Goal: understand how professional compliance tools work, to inform the Fintech Security Readiness Hub's MVP — not to copy them. See individual write-ups for sources and dates; everything below is current as of **2026-12-03**.

## Comparison

| Tool | Target company stage | Frameworks supported | Standout feature | Open-source? | Pricing model | Details |
| --- | --- | --- | --- | --- | --- | --- |
| [Vanta](vanta.md) | Startup → enterprise | 35+ (SOC 2, ISO 27001, PCI DSS, HIPAA, CMMC, FedRAMP, custom...) | Broadest framework catalog + in-platform auditor collaboration | No | Custom quote, not public | [vanta.md](vanta.md) |
| [Drata](drata.md) | Startup → enterprise (skews upmarket) | ~12+ named (30+ claimed): SOC 2, ISO 27001, PCI DSS 4.0, NIST CSF, DORA, NIS 2, custom... | Custom framework builder + AI Agent Governance module | No | ~$25k/yr platform + ~$7.5k/framework (3rd-party est.) | [drata.md](drata.md) |
| [Secureframe](secureframe.md) | SMB → regulated enterprise (tiered: Fundamentals/Complete/Defense) | 35+ claimed: SOC 2, ISO 27001, PCI DSS, HIPAA, NIST 800-53, CMMC 2.0 | Secureframe Agent (device-level evidence) | No | $7,500/yr entry tier (published) | [secureframe.md](secureframe.md) |
| [Sprinto](sprinto.md) | Lean/startup-leaning | 25+ automated / 200+ "digitized": SOC 2, ISO 27001, PCI DSS, DORA, CMMC | Transparent "automated vs. digitized" framework honesty | No | $7,500/yr + $2,000/framework (published) | [sprinto.md](sprinto.md) |
| [Thoropass](thoropass.md) | SMB → enterprise, first-timers to mature programs | 20+: SOC 1/2, ISO 27001, PCI DSS, NIST CSF 2.0, NIS2 | Bundled platform + in-house auditors (connected audit) | No | $8,700/yr platform + $5,800/yr audit (AWS Marketplace, published) | [thoropass.md](thoropass.md) |
| [CISO Assistant](ciso-assistant.md) | Solo/small team → enterprise | 200–220+: ISO 27001, NIST CSF, SOC 2, PCI DSS, NIS2, DORA, CMMC | NIST OLIR auto-mapping + SoA generation, self-hostable | **Yes** (Community Edition) | Free (Community) / custom (Pro) | [ciso-assistant.md](ciso-assistant.md) |

## Synthesis

All five commercial tools (Vanta, Drata, Secureframe, Sprinto, Thoropass) sell essentially the same core loop — connect integrations, continuously test controls, auto-collect evidence, map it across frameworks, and surface it in a Trust Center — and differentiate mainly on framework breadth, pricing transparency, and bundled services (Thoropass's in-house audit). None publish a single simple price list; the closest things to a real number are Secureframe's and Sprinto's ~$7,500/year entry tiers and Thoropass's itemized AWS Marketplace price — all still well beyond a pre-seed fintech's realistic budget, which validates this project's core premise that "too small for a GRC platform" is a real gap, not just an excuse. CISO Assistant is the structural outlier: it's a free, self-hostable risk/compliance *mapping and system-of-record* tool rather than a continuous-evidence-scanning product, and its architecture (NIST OLIR cross-framework mapping, methodology-agnostic risk engine, SoA generation) is the closest public reference for the control-mapping and risk-register data model this project needs to design in Phase 2. The clearest implication for the MVP: don't try to replicate continuous monitoring/integrations (explicitly out of scope per the brief) — instead borrow the *mapping, scoring, and trust-artifact* concepts (cross-framework control mapping, tiered scope by company profile, a shareable readiness summary) that don't require live infrastructure access.

## Open-source pick rationale
CISO Assistant was chosen over Eramba as the open-source comparison point because it has more active 2026 development activity, broader framework coverage (200+ vs. a narrower set), and — most relevant to this project — an explicit automatic cross-framework mapping engine (NIST OLIR) and SoA generation, which map directly onto this project's PCI DSS/SOC 2/NIST CSF/ISO 27001 compliance-mapping goals.
