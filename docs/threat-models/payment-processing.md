# Threat Model — Payment / Transaction Processing Surface

**Course link:** Week 5 — security operations, MITRE ATT&CK, OWASP API Top 10 (BOLA/IDOR); Week 6 —
asset security, data classification, laws & compliance (PCI DSS scope).
**Scope — important framing:** the Fintech Security Readiness Hub itself is a *study/assessment tool*,
not a payment processor — no real cardholder data or money moves through this app today (per
`CLAUDE.md`: this is a personal study project, not a product). This document therefore models the
**representative payment/transaction-processing data flow that a seed-stage fintech using this hub would
have**, treated as a teaching artifact: the same architecture pattern (client → app → tokenized
processor/BaaS → bank rails) that `DAT-04` (tokenization / scope reduction) and the `RISK-DAT-*`/
`RISK-VEN-*` rows in `data/risks/*.yaml` already assume. Where this hub's *own* code is in the flow
(e.g., if/when it stores a company's `handles_card_data` profile flag or displays risk-register findings
about a payment flow), those elements are called out explicitly as "hub's own data," distinct from the
"modeled fintech's payment flow" elements.
**MITRE ATT&CK version verified against:** Enterprise v20 (October 13, 2026), checked live against
attack.mitre.org on 2026-12-28.

---

## 1. Scope: actors, assets, trust boundaries, data flow

### 1.1 Actors

- **Customer** — the end user of the *modeled* fintech (not a user of this hub) initiating a payment.
- **Fintech's app/API** — the modeled company's own backend (what this hub's assessment questions are
  about).
- **Payment processor / BaaS partner** (e.g., Stripe-equivalent) — holds the actual cardholder data via
  tokenization (`DAT-04`).
- **Issuing/acquiring bank rails** — outside the modeled fintech's direct control.
- **Attacker (external)** — fraud ring, organized crime, opportunistic API abuser.
- **Attacker (insider)** — employee with excessive access to transaction data or admin tooling.
- **This hub's own app** — only present in the flow as the place where the modeled company's profile
  (`handles_card_data: true/false`) and assessment answers about this flow are recorded — the hub never
  touches the real transaction data itself.

### 1.2 Assets and CISSP Ch. 5 data classification

| Asset | Classification | Why |
|---|---|---|
| Raw cardholder data (PAN, CVV) if ever touched directly | Confidential | Regulated under PCI DSS at the highest tier; direct financial fraud risk. |
| Payment token (post-tokenization reference) | Private | Not usable for fraud on its own outside the tokenizing processor's system, but still ties to a specific customer and transaction. |
| Transaction record (amount, timestamp, counterparties, status) | Sensitive | Not "Confidential" like a raw PAN, but reveals financial behavior and is a high-value tampering/fraud target — rated above "Private." |
| Customer identity/KYC data linked to a transaction | Confidential | Direct PII tied to financial activity; GLBA/NYDFS-covered. |
| Webhook/callback secret (processor → fintech authenticity check) | Confidential | Compromise lets an attacker forge fake "payment succeeded" events. |
| This hub's own `handles_card_data` profile flag and assessment answers about this flow | Private | Reveals whether/how a specific startup handles cards and how mature its controls are — a roadmap for an attacker targeting that company, consistent with the "Sensitive" rating given to assessment data in `docs/threat-models/login-mfa.md`. |
| Aggregate/anonymized transaction volume stats (if ever shown as a benchmark) | Public | No individual-transaction detail, no restriction. |

### 1.3 Trust boundaries

1. **Customer device ↔ Fintech app** (internet-facing, TLS-protected).
2. **Fintech app ↔ Payment processor/BaaS** (API trust boundary; this is where tokenization — `DAT-04`
   — removes raw PAN from the fintech's own trust zone entirely).
3. **Processor ↔ Issuing/acquiring bank rails** (outside the modeled fintech's control — `RISK-VEN-01`
   territory: "a vendor breach is still the startup's incident in the eyes of customers and regulators").
4. **Fintech's customer-facing API ↔ fintech's internal transaction database** (where BOLA/IDOR risk
   lives — see row 2 below).
5. **Webhook trust boundary** — processor calling back into the fintech's own endpoint to confirm payment
   status; this inbound call must be authenticated as genuinely coming from the processor, not the
   customer's browser.

### 1.4 Data flow (Mermaid)

```mermaid
flowchart TB
    subgraph Internet["Internet (untrusted)"]
        CUST[Customer device/browser]
        ATT1[Attacker: forged/replayed requests, BOLA probing]
        ATT2[Attacker: webhook spoofing]
    end

    subgraph TB1["Trust boundary 1"]
        TLS1[TLS termination]
    end

    subgraph FintechApp["Modeled fintech's app/API (trusted zone)"]
        PAYAPI[Payment-initiation API endpoint]
        AUTHZ[Per-transaction authorization check - owner match]
        TXDB[(Transaction database)]
        WEBHOOK[Webhook receiver - processor callbacks]
        ADMINPANEL[Internal admin/ops panel]
    end

    subgraph TB2["Trust boundary 2: Fintech to Processor"]
        TOK[Tokenization boundary - DAT-04]
    end

    subgraph Processor["Payment processor / BaaS partner (third-party trust zone)"]
        PROC[Processor API - holds raw PAN via token vault]
        PROCWEBHOOK[Processor's outbound webhook sender]
    end

    subgraph TB3["Trust boundary 3: Processor to Bank rails"]
        RAILS[Issuing/acquiring bank rails - outside fintech's control]
    end

    subgraph Hub["This hub's own app (separate trust zone - study tool only)"]
        PROFILE[(CompanyProfile.handles_card_data flag)]
        ASSESS[(AssessmentResponse about this payment flow)]
    end

    CUST -->|"1 Submit payment (amount, token ref)"| TLS1 --> PAYAPI
    ATT1 -.->|"Forged transaction ID / another customer's resource ID (BOLA/IDOR)"| PAYAPI
    PAYAPI --> AUTHZ
    AUTHZ -->|"2 Verify caller owns this transaction/account"| TXDB
    PAYAPI -->|"3 Request charge (tokenized, no raw PAN)"| TOK --> PROC
    PROC -->|"4 Settle via"| RAILS
    PROC --> PROCWEBHOOK
    PROCWEBHOOK -->|"5 Signed webhook: payment result"| WEBHOOK
    ATT2 -.->|"Unsigned/forged webhook claiming fake success"| WEBHOOK
    WEBHOOK -->|"6 Verify signature, then update"| TXDB
    ADMINPANEL -->|"Internal review/refund/dispute handling"| TXDB
    PROFILE -.->|"Informs which hub assessment questions apply"| ASSESS
```

---

## 2. STRIDE per element + MITRE ATT&CK mapping + threat actors + ratings + controls

Same 1–5 Likelihood/Impact scale and `Exposure = Likelihood x Impact` formula as
`docs/risk-register-design.md`, applied as architecture-level inherent ratings for this modeled flow
(no assessment-answer adjustment — these assume only the controls explicitly marked "implemented"
below).

| # | Element / Threat | STRIDE | ATT&CK (tactic → technique) | Threat actor(s) | Likelihood | Impact | Exposure | Controls (type / function) | Residual risk |
|---|---|---|---|---|---|---|---|---|---|
| 1 | BOLA/IDOR — an authenticated customer manipulates a transaction/account ID in the API request to view or act on another customer's transaction | Tampering, InformationDisclosure, ElevationOfPrivilege | **No MITRE ATT&CK technique ID exists for this** — BOLA/IDOR is an **OWASP API Security Top 10** category (API1:2023 Broken Object Level Authorization), not an ATT&CK enterprise technique; ATT&CK models post-compromise adversary behavior, OWASP models application-layer design flaws. Marked explicitly rather than force-fitting an unrelated ATT&CK ID. | Opportunistic attacker (parameter tampering requires no special tooling); organized crime (systematic enumeration across many customer accounts for fraud) | 4 | 5 | 20 | **Technical/Preventive**: per-request server-side ownership check (`AUTHZ` node in the diagram) — verify the authenticated caller owns the specific transaction/account ID requested, on every call, never inferred from client-supplied data alone. **Technical/Detective**: anomaly detection on sequential-ID enumeration patterns. **Administrative/Preventive**: `DEV-03` code review specifically checking for object-level authorization on every new endpoint. | Medium — this is the single highest-exposure row in this model; BOLA is consistently the #1 real-world API finding in fintech/payment APIs industry-wide, and the control is 100% a development-discipline issue with no "set and forget" technical fix. |
| 2 | Payment fraud via social engineering / fraud ring — convincing a customer or employee to authorize a fraudulent transaction (incl. deepfake-assisted impersonation, per Arup 2024) | Spoofing, Repudiation | TA0040 Impact → T1657 Financial Theft | Fraud ring (deepfake-voice/video business-email-compromise style impersonation); organized crime | 4 | 4 | 16 | **Administrative/Preventive**: out-of-band confirmation for high-value or unusual transactions (`PPL-02`-equivalent training extended to "verify unusual payment requests through a second channel"); user training on social-engineering red flags. **Technical/Detective**: velocity/anomaly rules flagging transactions that deviate from the account's normal pattern. | Medium-High — this is largely a human-layer risk that technical controls only partially cover; explicitly the highest-impact row alongside BOLA because it is both high-likelihood (fraud rings actively target fintechs) and high-impact (direct monetary loss, hard to reverse). |
| 3 | Forged/replayed webhook claiming a payment succeeded when it did not (fake "payment confirmed" callback) | Spoofing, Tampering, Repudiation | TA0040 Impact → T1565 Data Manipulation (T1565.002 Transmitted Data Manipulation) | Organized crime; opportunistic attacker who discovers the webhook endpoint | 3 | 5 | 15 | **Technical/Preventive**: verify the processor's webhook signature (HMAC) on every callback before trusting it (`WEBHOOK` node); reject anything not signed with the shared secret; use an idempotency key so a replayed valid webhook cannot double-credit an account. **Technical/Detective**: reconcile webhook-reported status against a direct server-to-server status query to the processor periodically. | Low-Medium — signature verification, done correctly, closes most of this vector; residual risk is mainly "the webhook secret itself leaks" (same vector as `RISK-DEV-01`, leaked secret in source control). |
| 4 | Raw cardholder data exposure because tokenization boundary (`DAT-04`) is not actually enforced everywhere (e.g., a raw PAN logged by mistake, or an endpoint that bypasses the token vault) | InformationDisclosure | TA0009 Collection → T1530 Data from Cloud Storage (if logs/backups are the exposure path); TA0043 Reconnaissance → T1589 Gather Victim Identity Information (for an attacker specifically hunting for this class of leak before acting) | Organized crime (monetizes raw card data directly — far higher value than a token); negligent insider (accidental logging of sensitive fields) | 2 | 5 | 10 | **Technical/Preventive**: `DAT-04` tokenization/hosted-field architecture so raw PAN never reaches the fintech's own servers or logs in the first place (the strongest possible control here is architectural exclusion, not detection); log scrubbing/redaction for any field that could carry PAN-like patterns as defense in depth. **Technical/Detective**: automated log scanning for card-number-pattern regexes (a compensating control for the rare case tokenization is bypassed). | Low — if `DAT-04` is genuinely enforced (not just checked as a box), this risk approaches architectural impossibility rather than merely "mitigated," which is why PCI DSS scope reduction treats it as the highest-leverage decision for a seed-stage processor. |
| 5 | Endpoint/API denial of service against the payment-initiation endpoint specifically (as opposed to the whole site) | DenialOfService | TA0040 Impact → T1499 Endpoint Denial of Service | Organized crime (extortion-driven); opportunistic attacker; competitor-driven sabotage (lower likelihood, included for completeness) | 2 | 4 | 8 | **Technical/Preventive**: rate limiting specifically on the payment-initiation endpoint, separate from general site rate limits (M1037 Filter Network Traffic); circuit breaker to the processor to avoid cascading failure if the processor itself is degraded. **Technical/Detective**: endpoint-specific request-rate alerting distinct from the general login-endpoint alerting in `docs/threat-models/login-mfa.md`. | Low-Medium — payment endpoints are higher-value DoS targets than a login page (revenue-direct impact), so this is rated slightly higher likelihood than the equivalent row in the login/MFA model despite using the same underlying control pattern. |
| 6 | Insider misuse of the internal admin/ops panel to view, alter, or fraudulently refund transactions | Tampering, Repudiation, ElevationOfPrivilege | TA0004 Privilege Escalation → T1078 Valid Accounts (T1078.004 Cloud Accounts, as the closest ATT&CK analogue — this is a valid-credential insider-abuse scenario, not a novel exploit) | Malicious insider (employee with legitimate admin-panel access, acting outside authorized scope) | 2 | 4 | 8 | **Technical/Preventive**: least-privilege role separation for the admin/ops panel (`AC-02` equivalent — refund authority separated from general view access); dual-approval for refunds/disputes above a threshold. **Technical/Detective**: audit log of every admin-panel action against the transaction database, reviewed periodically (`GOV-02`/`AC-05` equivalents). | Low-Medium — dual-approval plus audit logging is a standard, well-understood layered defense for exactly this insider scenario; residual risk is collusion between two authorized approvers, which is a low-likelihood tail case appropriate to accept at this scale. |

---

## 3. Residual risk summary and open gaps

Highest-priority residual items for a company building this payment flow for real (i.e., guidance this
hub's assessment should surface to a user company that handles payments):

1. **Row 1 (BOLA/IDOR), exposure 20 — the single highest exposure in this model.** No MITRE ATT&CK
   technique exists for this because it is an application-design flaw category (OWASP API1:2023), not
   post-compromise adversary behavior — flagged explicitly rather than mapping a misleading ATT&CK ID.
   **Recommended next step for a user company:** object-level authorization checks on every API endpoint
   that accepts an ID, verified in code review (`DEV-03`) and ideally covered by an automated test that
   asserts "user A cannot fetch user B's transaction by ID."
2. **Row 2 (fraud-ring social engineering), exposure 16.** The highest-impact human-layer risk in this
   model; technical controls (velocity rules, anomaly detection) only partially cover intentional,
   authorized-looking fraudulent instructions. **Recommended next step:** out-of-band confirmation
   procedures for high-value/unusual transactions, consistent with the deepfake-aware framing in
   `RISK-PPL-01`.

Both items are the two rows this document recommends carrying forward into any future company-specific
risk-register entry for a hub user that answers "yes" to `handles_card_data` or otherwise operates a
payment-processing flow — the risk register's Access/Development categories already contain the generic
versions of several supporting controls (`AC-02`, `DEV-02`, `DEV-03`) referenced above.
