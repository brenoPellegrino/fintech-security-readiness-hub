# Threat Library Design — Phase 5 (STRIDE + MITRE ATT&CK)

**Course link:** Week 3 — threats, vulnerabilities, exploits; Week 5 — security operations, least
privilege, CVE, MITRE ATT&CK.
**Scope:** this phase formalizes threat-modeling data (STRIDE categories, MITRE ATT&CK technique and
mitigation mappings, and realistic threat-actor types) by **enriching the existing 21 risk entries** in
`data/risks/*.yaml`, plus two standalone Mermaid threat models for this hub's own highest-value attack
surfaces. **No C# was written in this phase.** The app-side loader/model changes (mirroring the existing
`RiskLibrary`/`Risk` pattern) are implemented separately, afterward, per the task's constraints.

---

## 0. MITRE ATT&CK version verified against

**ATT&CK Enterprise v20**, released October 13, 2026 (15 tactics, 227 techniques, 479 sub-techniques),
verified live against individual technique/tactic/mitigation pages on attack.mitre.org on **2026-12-28**
(the date this phase was completed).

The prior **v19** release (April 28, 2026) is still relevant to cite because it is the version that
**split the old "Defense Evasion" tactic into two new tactics**: **Stealth (TA0005)** and **Defense
Impairment (TA0112)**. This matters directly to this library: the risk register's informal `source` text
written during Phase 4 referenced `T1562 Impair Defenses` under "Defense Evasion" for RISK-INF-03. On
verification, `attack.mitre.org/techniques/T1562/` now **redirects** — the old technique's sub-techniques
were reorganized into new parent techniques under Defense Impairment (TA0112), and the single closest
live replacement is **T1685 "Disable or Modify Tools"**. RISK-INF-03 was corrected to cite T1685/TA0112
instead of the stale T1562 reference, with a note in its `source` field explaining the change. This is
exactly the kind of drift the task asked to catch rather than trust from memory.

**References (APA 7):**

MITRE. (2026). *MITRE ATT&CK®* (Version 20) [Knowledge base]. The MITRE Corporation.
https://attack.mitre.org

MITRE. (2026). *Updates — April 2026* [ATT&CK v19 release notes: Defense Evasion split into Stealth and
Defense Impairment]. The MITRE Corporation. https://attack.mitre.org/resources/updates/updates-april-2026/

MITRE. (2026). *Enterprise matrix* [Tactics, techniques, and mitigations reference]. The MITRE
Corporation. https://attack.mitre.org/matrices/enterprise/

(Harris, S., & Maymí, F. (2021). *CISSP all-in-one exam guide* (9th ed.). McGraw Hill. — Ch. 5 Asset
Security, used below for the data-classification labels; STRIDE itself originates from Microsoft's
Threat Modeling practice, taught in the course's Week 3 threats/vulnerabilities material.)

Every individual technique/tactic/mitigation ID used below was checked against its live
`attack.mitre.org/techniques/<ID>/` (or `/tactics/<ID>/`, `/mitigations/<ID>/`) page during this phase,
not pulled from memory or from the informal Phase 4 `source` text. Any ID this phase could not confidently
verify is marked `TODO-verify` in the data rather than guessed (see section 4).

---

## 1. Schema added to `data/risks/*.yaml`

Each of the 21 existing risk entries gained five new fields. **No existing field changed meaning, and no
`inherent_likelihood`, `inherent_impact`, or `mitigating_controls[].weight` value was touched** — this
phase is additive only, per the task's constraint not to alter the scoring model documented in
`docs/risk-register-design.md`.

```yaml
stride: [Spoofing, ElevationOfPrivilege]   # 1-3 items, PascalCase, parses as a C# enum list later
attack_techniques:
  - tactic_id: TA0006
    tactic_name: Credential Access
    technique_id: T1110
    technique_name: Brute Force
    subtechnique_id: T1110.004        # optional
    subtechnique_name: Credential Stuffing   # optional
attack_mitigations:
  - mitigation_id: M1032
    mitigation_name: Multi-factor Authentication
threat_actors:
  - "Organized crime (credential-stuffing operations using leaked-password lists ...)"
  - "Opportunistic attacker (automated bots probing any internet-facing login ...)"
source: "NIST IR 8286 (2020/Rev.1 2025); PCI DSS 4.0.1 Req. 8.4.2; ..."   # trimmed — ATT&CK moved out
```

### 1.1 `stride`

A list of 1–3 STRIDE categories (`Spoofing`, `Tampering`, `Repudiation`, `InformationDisclosure`,
`DenialOfService`, `ElevationOfPrivilege`) describing *what kind of security property this risk
violates if it materializes*, independent of any specific attacker or technique. Kept short (1–3, not
"all that technically apply") because a risk register entry should name the *dominant* STRIDE category
or two, not become a checklist — the same design philosophy as the 1–5 likelihood/impact scale in
`docs/risk-register-design.md` section 1: resolution matched to the decision, not maximal completeness.

### 1.2 `attack_techniques` / `attack_mitigations`

Structured MITRE ATT&CK mappings, each verified individually (see section 0). `attack_techniques` can be
an **empty list** — and is, for four of the 21 risks (RISK-GOV-01, RISK-GOV-02, RISK-RES-03, and partially
RISK-RES-01). This is intentional, not a gap to fill later: ATT&CK models *adversary behavior*, and a
handful of risks in this register describe the **absence of a governance or testing process** rather than
a technique an attacker executes (e.g., "no accountable owner for security decisions" has no ATT&CK
technique because it is a prerequisite that makes every *other* risk in the register harder to manage, not
itself something an attacker does). Forcing an ATT&CK mapping onto these would be exactly the kind of
invented precision this project's course materials warn against. Each such case is documented inline in
that risk's `source` field explaining why the list is empty.

`attack_mitigations` mirrors the real mitigation list from each technique's own ATT&CK page — in a few
cases this **differs from what the informal Phase 4 `source` text assumed**. For example, the old
RISK-INF-02 `source` cited `M1030 Network Segmentation` as a T1021 (Remote Services) mitigation; on
verification, MITRE's own T1021 page does **not** list M1030 among its mitigations (it lists M1047,
M1042, M1035, M1032, M1027, M1018). RISK-INF-02 keeps a note explaining this mismatch explicitly rather
than silently "fixing" the control mapping that the Phase 4 risk-register design already established —
the control `INF-02` (network segmentation) still reduces this risk's *real-world* likelihood even though
ATT&CK's own mitigation taxonomy for that one technique doesn't happen to list it; ATT&CK's mitigation
list is a useful cross-check, not the sole source of truth for which controls matter.

### 1.3 `threat_actors`

1–3 short strings per risk, each naming a realistic actor type **specific to that risk**, not a generic
boilerplate list repeated 21 times. Types used across the library, consistent with the fintech-specific
actor categories in this hub's own threat-modeling process: organized crime, malicious/negligent insider,
APT, opportunistic attacker, fraud ring, and (for the two risks where the primary threat genuinely is not
an adversary — RISK-RES-01's non-ransomware disruption scenarios) explicitly labeled "non-adversarial
disruption." Two named real-world patterns are referenced directly where they fit a specific risk: the
**C&M Software / PIX (Brazil, 2025)** insider-sold-credential incident for RISK-VEN-01, and the
**Arup (2024) deepfake-video-call wire-fraud** incident for RISK-PPL-01.

### 1.4 `source` (trimmed)

Previously, `source` informally jammed a mix of regulatory citations and unverified ATT&CK technique/
mitigation mentions into one free-text field (e.g., `"...MITRE ATT&CK T1110 Brute Force / T1078 Valid
Accounts, mitigation M1032..."`). ATT&CK content now lives in its own structured, verified fields;
`source` is trimmed to keep only the non-ATT&CK citation material (NIST IR 8286 series, PCI DSS 4.0.1
clauses, GLBA/NYDFS citations, NIST CSF 2.0 subcategories) — plus, where relevant, an explanatory note
about an ATT&CK ID correction or a deliberately empty `attack_techniques` list, so a reader does not need
to guess why a field looks sparse.

---

## 2. Why threats are modeled as an enrichment of risks, not a separate list

The task could have created a new `data/threats/*.yaml` entity with its own `Threat` model, cross-
referenced to risks by ID. This design **rejects that** for the same single-source-of-truth reason the
Phase 4 risk register itself exists: a "threat" in the STRIDE/ATT&CK sense and a "risk" in the NIST IR
8286 sense describe **the same underlying thing** at this company's scale — an undesired event, its
likelihood, its impact, and what mitigates it. Specifically:

1. **No duplicate likelihood/impact/weight data to drift out of sync.** If threats were a separate list,
   every risk-register scoring change (a control answered differently, a weight retuned) would need a
   matching update in two places, with no enforced link — exactly the kind of duplication NIST IR 8286's
   own CSRR model is designed to avoid by keeping one register per identified risk.
2. **`mitigating_controls` already *is* the risk's control mapping.** STRIDE/ATT&CK mitigations
   (`attack_mitigations`) are an additional, more granular *lens* on the same controls, not a competing
   list — e.g., RISK-AC-01's `mitigating_controls` already points to `AC-01` (MFA); its
   `attack_mitigations` entry `M1032 Multi-factor Authentication` is the ATT&CK-standard name for the same
   real-world control, cross-checked against an independent taxonomy rather than invented twice.
3. **A 21-row register a 2–15 person startup can actually read stays readable.** Splitting threats and
   risks into two tables for the same 21 real-world bad outcomes would double the surface area a founder
   has to reconcile, with no added decision-making value at this company's scale — the same "overhead with
   no payoff for a tiny team" reasoning `docs/risk-register-design.md` section 4.3 already applies to why
   this hub's POA&M is deliberately smaller than a federal one.
4. **It matches how the course frames the material.** Week 3 (threats/vulnerabilities/exploits) and Week
   5 (MITRE ATT&CK) are presented as *deeper analysis of the same risks* already surfaced in Week 4's risk
   register, not a separate inventory — this design mirrors that teaching sequence in the data model
   itself.

The two standalone documents in `docs/threat-models/` (section 3 below) are the deliberate exception:
they model *this hub's own* attack surface (its login/MFA flow, its payment-processing flow) as
architecture-level STRIDE diagrams, which is a different artifact from a company-profile risk register
entry and does not have a natural 1:1 risk-register row to attach to — hence they stand alone, as the
task specifies, while still referencing the same control IDs where relevant (e.g., `AC-01` MFA appears in
both the risk register and the login/MFA threat model, because it is the same real control looked at from
two different documents' purposes).

---

## 3. Standalone threat models (this hub's own attack surface)

Two Mermaid-diagram threat models were produced for the Fintech Security Readiness Hub's own two most
security-critical data flows, following the standard threat-modeling process (actors, CISSP Ch. 5 data
classification, trust boundaries, STRIDE per element, ATT&CK mapping, threat actors, likelihood/impact/
exposure 1–5, layered controls by type+function, residual risk):

- **`docs/threat-models/login-mfa.md`** — the account-takeover path: credential submission, MFA
  challenge, session issuance, and the admin-escalation path behind ASP.NET Core Identity.
- **`docs/threat-models/payment-processing.md`** — the payment/transaction-processing path: a company
  profile's assessment data flowing through the risk-scoring engine is not itself "payment processing" in
  this *study* app (no real money moves through this hub) — this model instead treats the hub's own
  **simulated/representative payment-processing data flow** (as a teaching artifact for Week 5's security
  operations and OWASP API Top 10 material) the way a real fintech's integration with a processor/BaaS
  partner would need to be modeled, explicitly scoped as such in that document's header.

These two documents are intentionally **not** tied 1:1 to the 21 risk-register rows — they are
architecture-specific deep dives, though several of the same control IDs (`AC-01`, `AC-02`, `AC-04`,
`DAT-02`, `DAT-03`, `DEV-01`) naturally reappear because they are the same real controls.

---

## 4. `TODO-verify` items left for follow-up

One item could not be verified to the standard this phase requires and is marked `TODO-verify` directly
in the data rather than guessed:

- **RISK-AC-03** (`"Unattended, still-logged-in session is used by someone else"`): MITRE ATT&CK Enterprise
  has **no dedicated technique** for abuse of an already-unlocked, already-authenticated local session by
  a second physical party (the closest adjacent techniques — T1078 Valid Accounts, T1563 Remote Service
  Session Hijacking — both assume either stolen credentials or a *remote* service session, neither of
  which matches "walked up to an unlocked, logged-in workstation"). `T1078 Valid Accounts` is used as the
  best available approximation (the attacker is, functionally, acting as the valid account holder without
  needing credentials), but its `subtechnique_id`/`subtechnique_name` fields are explicitly set to
  `TODO-verify` with an inline explanation, flagging this as a mapping to revisit if MITRE adds a more
  specific technique in a future release, rather than forcing a false precision onto a sub-technique that
  does not actually fit.

No other technique, tactic, or mitigation ID in this phase required a `TODO-verify` marker — all others
were confirmed directly against their live attack.mitre.org pages during this session (2026-12-28).

---

## 5. Summary table — all 21 risks, STRIDE tags, and primary ATT&CK technique

"Primary ATT&CK technique" = the first entry in that risk's `attack_techniques` list (its dominant
technique when more than one is mapped). Risks with an empty `attack_techniques` list show "—".

| Risk ID | Title (short) | STRIDE | Primary ATT&CK technique |
|---|---|---|---|
| RISK-GOV-01 | No accountable owner for security | Repudiation | — (governance gap, not an adversary technique) |
| RISK-GOV-02 | No risk register maintained | Repudiation | — (governance gap, not an adversary technique) |
| RISK-GOV-03 | No IR / breach-notification plan | Repudiation, DenialOfService | T1486 Data Encrypted for Impact (TA0040 Impact) |
| RISK-PPL-01 | Phishing / social engineering | Spoofing, Tampering | T1566 Phishing → T1566.002 Spearphishing Link (TA0001 Initial Access) |
| RISK-PPL-02 | Former employee keeps access | Spoofing, ElevationOfPrivilege | T1078 Valid Accounts → T1078.004 Cloud Accounts (TA0001 Initial Access) |
| RISK-AC-01 | No MFA, account takeover | Spoofing, ElevationOfPrivilege | T1110 Brute Force → T1110.004 Credential Stuffing (TA0006 Credential Access) |
| RISK-AC-02 | Over-broad/shared admin access | ElevationOfPrivilege, Repudiation | T1078 Valid Accounts → T1078.004 Cloud Accounts (TA0004 Privilege Escalation) |
| RISK-AC-03 | Unattended session abused | Spoofing | T1078 Valid Accounts (TA0001 Initial Access) — imperfect fit, see §4 TODO-verify |
| RISK-DAT-01 | Data never classified | InformationDisclosure | T1619 Cloud Storage Object Discovery (TA0007 Discovery) |
| RISK-DAT-02 | Unencrypted data at rest leaked | InformationDisclosure | T1530 Data from Cloud Storage (TA0009 Collection) |
| RISK-DAT-03 | Data intercepted in transit | InformationDisclosure, Tampering | T1557 Adversary-in-the-Middle (TA0006 Credential Access) |
| RISK-INF-01 | Misconfigured internet-facing resource | Tampering, ElevationOfPrivilege | T1190 Exploit Public-Facing Application (TA0001 Initial Access) |
| RISK-INF-02 | Dev/staging breach reaches production | ElevationOfPrivilege, Tampering | T1021 Remote Services → T1021.004 SSH (TA0008 Lateral Movement) |
| RISK-INF-03 | No logging/monitoring, slow detection | Repudiation, Tampering | T1685 Disable or Modify Tools (TA0112 Defense Impairment) |
| RISK-DEV-01 | Leaked secret in source control | InformationDisclosure, ElevationOfPrivilege | T1552 Unsecured Credentials → T1552.001 Credentials In Files (TA0006 Credential Access) |
| RISK-DEV-02 | Vulnerable dependency / unreviewed code | Tampering, ElevationOfPrivilege | T1195 Supply Chain Compromise → T1195.001 (TA0001 Initial Access) |
| RISK-VEN-01 | Critical vendor breached | InformationDisclosure, Tampering | T1195 Supply Chain Compromise → T1195.002 (TA0001 Initial Access) |
| RISK-VEN-02 | Terminated vendor access never removed | Spoofing, ElevationOfPrivilege | T1078 Valid Accounts → T1078.002 Domain Accounts (TA0001 Initial Access) |
| RISK-RES-01 | Major outage, no BCP | DenialOfService | T1498 Network Denial of Service (TA0040 Impact) — partial fit, see risk's `source` note |
| RISK-RES-02 | Recovery exceeds RTO/RPO | DenialOfService, Tampering | T1486 Data Encrypted for Impact (TA0040 Impact) |
| RISK-RES-03 | Untested IR/BCP/DRP plans | Repudiation | — (plan-quality gap, not an adversary technique) |

---

## 6. What's next (not this phase)

Per the task's constraints, this phase touched **only** `data/risks/*.yaml` (enrichment) and `docs/`
(this design doc plus the two standalone threat models). No C#, `.csproj`, or files under `src/`/`tests/`
were created or modified. The forthcoming app-side work (separate phase) is expected to:

- Extend the `Risk` domain model and its YamlDotNet deserialization to include `Stride` (as a
  `List<StrideCategory>` enum), `AttackTechniques`, `AttackMitigations`, and `ThreatActors`, mirroring the
  existing `RiskLibrary`/`Risk` loader pattern referenced in the task.
- Surface STRIDE tags and ATT&CK technique/mitigation references in the risk register UI (e.g., a
  MudBlazor chip set per row) without altering the exposure/POA&M computation this phase deliberately left
  untouched.
