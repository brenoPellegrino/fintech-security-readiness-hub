# Threat Model — Login / MFA (Account Takeover Path)

**Course link:** Week 5 — security operations, least privilege, access control, MITRE ATT&CK.
**Scope:** the Fintech Security Readiness Hub's own authentication surface — ASP.NET Core Identity
with TOTP MFA, policy-based authorization, and the session that results from a successful login. This
is the hub's *own* app-security surface (per `CLAUDE.md`'s "security by design — the app must practice
what it teaches"), not a risk-register row about a user company's MFA posture (that is `RISK-AC-01` in
`data/risks/access.yaml`). This document and the risk register deliberately reuse the same control IDs
(`AC-01`, `AC-04`, `PPL-02`) where the same real-world control applies to both.
**MITRE ATT&CK version verified against:** Enterprise v20 (October 13, 2026), checked live against
attack.mitre.org on 2026-12-28 — same verification pass as `docs/threat-library-design.md`.

---

## 1. Scope: actors, assets, trust boundaries, data flow

### 1.1 Actors

- **Founder/admin user** — the startup's own staff logging in to see their company's assessment, risk
  register, and POA&M.
- **Attacker (external)** — credential-stuffing bot, phishing operator, or targeted fraud-ring actor.
- **Attacker (insider)** — a disgruntled former collaborator or a coworker who misuses physical/session
  access (mirrors `RISK-AC-03`/`RISK-PPL-02` in the main risk register, now viewed at the architecture
  level for this app specifically).
- **Identity provider / MFA** — ASP.NET Core Identity + TOTP (no external IdP in the MVP).
- **Database** — PostgreSQL (EF Core), holding Identity's user/credential/MFA-secret tables and this
  hub's own `CompanyProfile`/`AssessmentResponse` data.

### 1.2 Assets and CISSP Ch. 5 data classification

| Asset | Classification | Why |
|---|---|---|
| Password hash | Confidential | Direct credential material; compromise = account takeover. |
| TOTP shared secret (MFA seed) | Confidential | Compromise defeats the second factor entirely, not just one login. |
| Session cookie / auth token | Confidential | Bearer credential for the remainder of its validity — equivalent to the password for that window. |
| Company profile (payments/lending/wallet type, cloud provider, team size) | Private | Business-sensitive but not individually identifying a consumer; still reveals competitive/security posture if leaked. |
| Assessment answers + risk register scores | Sensitive | Reveals exactly which security controls a specific startup lacks — a ready-made attack roadmap against that company if leaked, so rated above "Private" despite not being regulated PII. |
| Audit log of logins/admin actions | Private | Needed for incident investigation and accountability; moderate sensitivity. |
| Marketing/public pages | Public | No restriction. |

### 1.3 Trust boundaries

1. **Internet ↔ Blazor Server app** (browser to ASP.NET Core Interactive Server render boundary).
2. **App ↔ PostgreSQL** (application trust boundary to the data store).
3. **Authenticated user ↔ Admin-privileged user** (authorization boundary inside the same app — policy-
   based authorization gate per `CLAUDE.md`).
4. **Session establishment boundary** — the moment between "password accepted" and "MFA challenge
   passed," which is itself a distinct, narrower trust boundary attackers specifically target (MFA
   fatigue, session-fixation).

### 1.4 Data flow (Mermaid)

```mermaid
flowchart TB
    subgraph Internet["Internet (untrusted)"]
        U[User browser]
        ATT1[Attacker: credential stuffing / phishing]
        ATT2[Attacker: MFA fatigue / SIM-swap / AiTM proxy]
    end

    subgraph TB1["Trust boundary 1: Internet to App"]
        direction TB
        LB[TLS termination / reverse proxy]
    end

    subgraph App["Blazor Web App - Interactive Server (trusted)"]
        LGN[Login page - ASP.NET Core Identity]
        MFA[TOTP MFA challenge]
        SESS[Session / auth cookie issuance]
        AUTHZ[Policy-based authorization gate]
        ADMIN[Admin-privileged pages]
        USERPG[Standard user pages: Profile, Assessment, Risk Register]
        AUDIT[Audit log writer]
    end

    subgraph TB2["Trust boundary 2: App to Data"]
        direction TB
        EF[EF Core data access layer]
    end

    subgraph DB["PostgreSQL (trusted, encrypted at rest)"]
        IDTBL[(Identity tables: password hash, MFA secret)]
        APPTBL[(CompanyProfile, AssessmentResponse, Risk/POA&M data)]
        AUDITTBL[(Audit log table)]
    end

    U -->|"1 Submit credentials (HTTPS)"| LB --> LGN
    ATT1 -.->|"Credential stuffing / stolen password"| LGN
    LGN -->|"2 Verify password hash"| EF --> IDTBL
    LGN -->|"3 Challenge second factor"| MFA
    ATT2 -.->|"MFA prompt-bombing / SIM-swap / AiTM relay"| MFA
    MFA -->|"4 Verify TOTP"| EF
    MFA -->|"5 Issue session"| SESS
    SESS -->|"6 Write login event"| AUDIT --> EF --> AUDITTBL
    SESS --> AUTHZ
    AUTHZ -->|"Standard role"| USERPG --> EF --> APPTBL
    AUTHZ -->|"Admin role"| ADMIN --> EF --> APPTBL
```

---

## 2. STRIDE per element + MITRE ATT&CK mapping + threat actors + ratings + controls

Likelihood/Impact/Exposure use the same 1–5 scale and `Exposure = Likelihood x Impact` formula as
`docs/risk-register-design.md` section 1–2, applied here at the architecture-element level rather than
the company-assessment level (no assessment-answer adjustment applies to this document — these are
inherent ratings for this hub's own design, which already assumes only the controls explicitly checked
"implemented" below).

| # | Element / Threat | STRIDE | ATT&CK (tactic → technique) | Threat actor(s) | Likelihood | Impact | Exposure | Controls (type / function) | Residual risk |
|---|---|---|---|---|---|---|---|---|---|
| 1 | Credential stuffing / password spraying against the login form | Spoofing | TA0006 Credential Access → T1110 Brute Force (T1110.003 Password Spraying, T1110.004 Credential Stuffing) | Organized crime (automated credential-stuffing operations); opportunistic attacker | 5 | 4 | 20 | **Technical/Preventive**: `AC-01` MFA enforced on all accounts (M1032); rate limiting + account lockout after N failed attempts (M1036 Account Use Policies); strong password policy via Identity (M1027). **Technical/Detective**: failed-login alerting in audit log. | Low-Medium — MFA defeats most of this vector even if a password is stolen; residual risk is mainly MFA-fatigue/bypass (row 2). |
| 2 | MFA fatigue / prompt bombing, SIM-swap of SMS OTP, or adversary-in-the-middle proxy relaying the TOTP in real time | Spoofing, ElevationOfPrivilege | TA0006 Credential Access → T1621 MFA Request Generation; T1111 Multi-Factor Authentication Interception; T1557 Adversary-in-the-Middle | Fraud ring (targeted account-takeover campaigns); organized crime | 3 | 5 | 15 | **Technical/Preventive**: TOTP (app-based) only — **no SMS OTP**, which removes the SIM-swap vector entirely (this is a deliberate architecture decision, not just a control checkbox); rate-limit MFA attempts (M1036); phishing-resistant design note — TOTP alone is still AiTM-relayable, so this is flagged as the single highest residual item below. **Administrative/Preventive**: `PPL-02` security-awareness training on "only approve an MFA prompt you triggered yourself." | **Medium — residual risk accepted at this MVP stage.** TOTP is not phishing-resistant (unlike WebAuthn/FIDO2); a real-time AiTM proxy can still relay a valid TOTP code once. Documented here as a known gap for a future hardening pass (WebAuthn support), consistent with `docs/security-decisions.md` norms. |
| 3 | Session cookie theft (XSS, malware, stolen device) used to impersonate an already-authenticated session | Spoofing, InformationDisclosure | TA0006 Credential Access → T1539 Steal Web Session Cookie | Opportunistic attacker; malicious insider (shared/unattended device, mirrors `RISK-AC-03`) | 3 | 4 | 12 | **Technical/Preventive**: HttpOnly + Secure + SameSite cookie flags (ASP.NET Core Identity default); `AC-04`-equivalent idle-session timeout; TLS everywhere (no mixed content) per `CLAUDE.md` "encryption in transit." **Technical/Detective**: anomalous-login alerting (new device/IP) — not yet implemented in MVP, flagged below. | Medium — cookie-theft path is narrowed by HttpOnly/Secure/SameSite, but anomalous-session detection is a gap (see section 3). |
| 4 | Phishing email impersonating the hub (fake login page) to harvest credentials directly | Spoofing | TA0001 Initial Access → T1566 Phishing (T1566.002 Spearphishing Link) | Fraud ring; organized crime | 3 | 4 | 12 | **Administrative/Preventive**: `PPL-02` training; SPF/DKIM/DMARC on the hub's outbound domain so attackers cannot spoof "from" the real domain. **Technical/Preventive**: MFA (`AC-01`) still blocks takeover even if the password is phished. | Low-Medium — MFA is the dominant mitigating factor; residual risk is the AiTM-relay case already captured in row 2. |
| 5 | Privilege escalation: a standard user discovers/exploits a path to reach admin-only pages (authorization bypass at trust boundary 3) | ElevationOfPrivilege, Tampering | TA0004 Privilege Escalation → T1078 Valid Accounts (T1078.004 Cloud Accounts, as the closest ATT&CK analogue to abusing an existing valid-but-under-privileged account to reach restricted functionality) | Malicious insider; opportunistic attacker probing authorization logic | 2 | 5 | 10 | **Technical/Preventive**: policy-based authorization enforced server-side only (never trust client-side UI hiding — explicit `CLAUDE.md` rule for any future WASM code); least-privilege role design (`AC-02` equivalent); server-side re-check of authorization on every protected server-side action, not just page-load. **Technical/Detective**: `AC-05`-equivalent quarterly review of who holds the admin role in this hub's own user base. | Low — server-rendered Interactive Server mode means no authorization logic ever ships to the browser, which structurally closes the most common WASM-era bypass class. |
| 6 | Repudiation: an admin denies having made a sensitive change (e.g., editing another account's data) because no audit trail exists | Repudiation | — (process/architecture gap, not an adversary technique — same reasoning as the governance risks in `docs/threat-library-design.md` section 1.2) | Malicious insider | 2 | 3 | 6 | **Technical/Detective**: audit log of sensitive actions (login, role change, data edit) with user ID, timestamp, action — explicit `CLAUDE.md` security-by-design requirement. **Administrative/Detective**: periodic audit-log review by the named security owner (`GOV-02` equivalent). | Low — audit logging is already a stated MVP requirement; residual risk is mainly "log exists but nobody reviews it," a process gap rather than a technical one. |
| 7 | Denial of service against the login endpoint itself (credential-stuffing bot traffic or a deliberate flood) degrades availability for legitimate users | DenialOfService | TA0040 Impact → T1498 Network Denial of Service | Opportunistic attacker; organized crime (as a smokescreen for a simultaneous credential-stuffing run) | 2 | 3 | 6 | **Technical/Preventive**: rate limiting at the reverse-proxy/WAF layer (M1037 Filter Network Traffic); hosting-platform DDoS protection (Azure App Service tier default). **Technical/Detective**: request-rate alerting. | Low — low likelihood for a seed-stage app with limited attacker incentive to DoS a non-payment-processing demo app; kept for completeness since the login endpoint is still internet-facing. |

---

## 3. Residual risk summary and open gaps

The two rows carrying the highest residual exposure after controls are:

1. **Row 2 (MFA-fatigue/AiTM relay of TOTP), exposure 15.** TOTP is the right MVP choice (free, no SMS/
   SIM-swap exposure, satisfies PCI DSS/GLBA/NYDFS's "a second factor" requirement), but it is not
   phishing-resistant. **Recommended next step:** evaluate WebAuthn/FIDO2 passkeys as a stronger second
   factor once the user base justifies the added complexity — tracked as a candidate POA&M item for this
   hub's own security backlog, not the user-facing risk register.
2. **Row 3 (session-cookie theft / anomalous-session detection gap), exposure 12.** Cookie flags are
   correctly set by default, but there is no automated "new device/new location" login alert yet.
   **Recommended next step:** add a lightweight anomalous-login detector (IP/device fingerprint change)
   before the first external user onboarding, logged via the same audit-log mechanism as row 6.

Both gaps are explicitly accepted at this MVP/study-project stage (per NIST IR 8286's residual-risk
principle: response reduces, it does not eliminate) and are suitable candidates to document in
`docs/security-decisions.md` as a logged, intentional decision rather than an unnoticed gap.
