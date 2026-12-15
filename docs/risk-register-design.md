# Risk Register Design — Phase 4 (Risk register, scoring, POA&M)

**Course link:** Week 4 — BCP/DRP, NIST IR 8286 series (risk register, appetite/tolerance, POA&M)
**Scope:** residual-risk scoring and POA&M generation logic for the Fintech Security Readiness Hub.
This note is the spec; `data/risks/*.yaml` is the content; no C# is written here by design (per task).

## 0. Sources and current NIST IR 8286 status (verify this before citing elsewhere)

As of this writing (December 2026), the **original NIST IR 8286 and IR 8286A were both withdrawn on
December 18, 2025** and superseded in place:

- NIST IR 8286 → **NIST IR 8286 Rev. 1**, *Integrating Cybersecurity and Enterprise Risk Management
  (ERM)* (Dec. 2025). Defines the Cybersecurity Risk Register (CSRR) with (per the current CSRC
  record) 12 fields: ID, priority, risk description, category, likelihood, impact, exposure rating,
  response type, response cost, response description, owner, and status.
- NIST IR 8286A → **NIST IR 8286Ar1**, *Identifying and Estimating Cybersecurity Risk for Enterprise
  Risk Management* (Dec. 2025). Supplies the likelihood/impact estimation detail behind the CSRR.
- NIST IR 8286B (unchanged at time of writing) is the source for the **appetite vs. tolerance**
  distinction used in section 3 below.

This design uses the Rev. 1 field set and terminology throughout. Where this doc says "NIST IR 8286"
without a revision, it means the concept is stable across both the withdrawn and current revisions.

**References (APA 7):**

National Institute of Standards and Technology. (2025). *Integrating cybersecurity and enterprise risk
management (ERM)* (NIST IR 8286 Rev. 1). U.S. Department of Commerce.
https://csrc.nist.gov/pubs/ir/8286/final

National Institute of Standards and Technology. (2025). *Identifying and estimating cybersecurity risk
for enterprise risk management* (NIST IR 8286Ar1). U.S. Department of Commerce.
https://csrc.nist.gov/pubs/ir/8286/a/r1/final

National Institute of Standards and Technology. (2021). *Supply chain risk management practices for
federal information systems and organizations: Risk appetite and risk tolerance* (NIST IR 8286B). U.S.
Department of Commerce.

National Institute of Standards and Technology. (2024). *The NIST Cybersecurity Framework (CSF) 2.0*.
U.S. Department of Commerce. https://www.nist.gov/cyberframework

(Harris, S., & Maymí, F. (2021). *CISSP all-in-one exam guide* (9th ed.). McGraw Hill. — Ch. 2 Risk
Management, Ch. 3 BCP, used for the appetite/tolerance and BCP/DRP framing below.)

---

## 1. Likelihood / impact scale: 1–5, not Low/Medium/High

**Decision: a 5-point ordinal scale (1 = Low ... 5 = Very High) for both likelihood and impact.**

| Score | Likelihood meaning (this fintech, 12-month horizon) | Impact meaning (this fintech) |
|---|---|---|
| 1 | Rare — would require an unusual combination of failures | Negligible — minor inconvenience, no customer or regulatory exposure |
| 2 | Unlikely — possible but no specific reason to expect it this year | Minor — contained, no customer data involved, fixed same-day |
| 3 | Possible — plausible given typical startup practices, has happened to peers | Moderate — limited customer impact, recoverable, some cost/time to fix |
| 4 | Likely — would be mildly surprising if this did *not* happen without the relevant control | Major — real customer data or money exposed, regulatory notice likely, costly to fix |
| 5 | Almost certain — actively exploited in the wild against companies like this one | Severe — large-scale breach, legal/regulatory penalty, existential to a seed-stage company |

**Why 1–5 instead of 3-level Low/Medium/High for a pre-seed/seed fintech:**

1. **Resolution matches the decision, not the company's maturity.** A 3-level scale collapses too much:
   e.g., "no MFA" (RISK-AC-01) and "no idle-session timeout" (RISK-AC-03) would both land in "High
   likelihood," even though one is near-certain and actively exploited and the other requires physical
   or network proximity. A 5-point scale lets the register distinguish them without inventing false
   precision (we are *not* claiming a 1–100 quantitative scale here — see section 5 for when the
   quantitative ALE model, which does need real dollars, kicks in instead).
2. **It is still small enough for a non-technical founder to use.** NIST IR 8286Ar1 explicitly supports
   qualitative/semi-quantitative scales sized to the organization; a seed-stage team of 2–15 people does
   not need the finer scales (10-point, or a full quantitative distribution) that a bank's enterprise risk
   function would use. 5 points is the common middle ground used across CISSP risk-matrix teaching
   examples and is small enough to memorize.
3. **It multiplies cleanly.** Exposure = Likelihood × Impact on a 1–5 scale yields a 1–25 range, which
   maps naturally onto a 5×5 heat map — the most widely taught risk-matrix shape in both NIST guidance
   and CISSP Ch. 2, making the appetite/tolerance bands in section 4 easy to defend to a non-specialist
   board member or investor.

Each risk in `data/risks/*.yaml` stores `inherent_likelihood` and `inherent_impact` on this 1–5 scale —
this is the risk with **no controls from `data/controls/` implemented at all**, i.e., the NIST IR 8286
"initial" baseline before any response. The assessment answers then move the *likelihood* (never the
impact — see section 2) to compute **residual exposure**.

---

## 2. Exposure formula and the residual-risk rule

### 2.1 Inherent exposure (baseline, before any assessment answers)

```
InherentExposure = InherentLikelihood × InherentImpact        (range: 1–25)
```

**Example (RISK-AC-01, "stolen or guessed password takes over an account"):**
`InherentLikelihood = 5`, `InherentImpact = 5` → `InherentExposure = 25` (worst case on the grid — this
is deliberately the single highest-inherent-risk entry in the library, matching PCI DSS/GLBA/NYDFS all
treating MFA as near-mandatory).

### 2.2 Why only likelihood moves, not impact

A mitigating control (e.g., MFA, encryption, an IR plan) makes the bad event **less likely to succeed**,
or **catches/contains it faster** — but it does not change *what happens to the business if the event
still occurs*. Impact is a property of the asset and the threat (e.g., "customer financial data for N
users is exposed"), not of whether a given control was implemented. This mirrors how NIST IR 8286Ar1
treats likelihood and impact as separate estimation steps, and keeps the model simple enough that a
reviewer can audit it by hand: **only likelihood is adjusted by assessment answers; impact is fixed at
its inherent rating for a given risk.**

(Exception acknowledged for a future phase, not implemented now: a response like cyber insurance —
see section 2.5 — changes the *financial consequence borne by the company*, which is closer to an
impact-side adjustment. This hub keeps that entirely inside the quantitative ALE model in section 5,
and keeps the 1–5 qualitative impact rating untouched, to avoid mixing two different scales.)

### 2.3 Single-control case: how one assessment answer moves likelihood

Each `mitigating_controls` entry in `data/risks/*.yaml` has a `weight` from 0.0–1.0: the share of the
risk's inherent likelihood that *this specific control, if fully implemented*, is responsible for
holding down. Define a **reduction factor per answer**:

| AssessmentAnswer | Reduction factor `r` | Rationale |
|---|---|---|
| `Yes` | 1.00 | Control is fully implemented — apply its full weighted reduction. |
| `Partial` | 0.50 | Control exists but is incomplete — NIST IR 8286Ar1 allows partial-effectiveness estimates rather than forcing a binary; half credit is the simplest defensible default for a 2-state partial. |
| `No` | 0.00 | Control absent — no reduction; inherent likelihood for that control's share stands. |
| `NotApplicable` | 1.00 | Treated the same as `Yes` — if the control genuinely does not apply (e.g., `DAT-04` tokenization for a company that doesn't handle card data), its portion of the risk is not something this control family can mitigate *for this company*, so it is excluded from the "unaddressed" pool rather than penalized. The risk's own `applies_if`-equivalent scoping is expected to already exclude risks whose only controls are N/A for this company profile; this rule covers the remaining edge cases cleanly. |
| `Unanswered` | 0.00 | No credit until answered — treated as the conservative (`No`) case so an incomplete assessment never silently under-counts risk. |

For a single control with weight `w` and answer reduction `r`, the **likelihood reduction contributed by
that control** is:

```
ControlReduction = w × r
```

### 2.4 Multiple controls on the same risk: how they combine

Controls for the same risk are **summed, not multiplied**, because each `weight` already represents a
disjoint share of the inherent likelihood (weights are authored to sum to ≤ 1.0 per risk in
`data/risks/*.yaml`; any remainder is likelihood no listed control addresses, and is never reduced).

```
TotalReduction = Σ (weight_i × r_i)   for each mitigating control i on the risk
ResidualLikelihoodFactor = 1 − TotalReduction        (clamped to [0, 1])
ResidualLikelihood = round( InherentLikelihood × ResidualLikelihoodFactor )   (minimum 1)
ResidualImpact = InherentImpact                       (unchanged — see 2.2)
ResidualExposure = ResidualLikelihood × ResidualImpact
```

Rounding rule: round to the nearest whole number on the 1–5 scale, with **round-half-up**, and never
let `ResidualLikelihood` go below 1 (a risk is never scored as impossible just because every known
control is in place — residual risk is a core NIST IR 8286 idea: response ≠ elimination). This is also
exactly why "transfer" (cyber insurance, vendor contracts) is modeled in this hub as *reducing* exposure,
never zeroing it (Karabacak, personal communication context in course materials; also the standard
CISSP Ch. 2 treatment of risk transfer).

**Worked example — two controls, mixed answers (RISK-GOV-03, "no incident response or breach
notification plan"):**

`InherentLikelihood = 3`, `InherentImpact = 5`, controls: `GOV-04` (weight 0.6), `GOV-05` (weight 0.4).

Case A — `GOV-04 = No`, `GOV-05 = No`:
```
TotalReduction = (0.6 × 0) + (0.4 × 0) = 0
ResidualLikelihoodFactor = 1 − 0 = 1.0
ResidualLikelihood = round(3 × 1.0) = 3
ResidualExposure = 3 × 5 = 15
```

Case B — `GOV-04 = Yes`, `GOV-05 = No`:
```
TotalReduction = (0.6 × 1.0) + (0.4 × 0) = 0.6
ResidualLikelihoodFactor = 1 − 0.6 = 0.4
ResidualLikelihood = round(3 × 0.4) = round(1.2) = 1
ResidualExposure = 1 × 5 = 5
```

Case C — `GOV-04 = Yes`, `GOV-05 = Partial`:
```
TotalReduction = (0.6 × 1.0) + (0.4 × 0.5) = 0.6 + 0.2 = 0.8
ResidualLikelihoodFactor = 1 − 0.8 = 0.2
ResidualLikelihood = round(3 × 0.2) = round(0.6) → clamp to minimum 1
ResidualExposure = 1 × 5 = 5
```
(Case B and C land on the same residual likelihood here only because of rounding + the floor of 1;
that's expected behavior for a qualitative 1–5 scale, not a bug — it is one reason this hub also offers
the quantitative ALE mode in section 5 for a founder who wants more resolution than 1–5 can give.)

### 2.5 "Transfer" responses (insurance/contracts) — explicitly not risk elimination

Per the task's grounding instruction and Prof. Karabacak's framing: a `response = transfer` entry in the
register (e.g., RES-05 cyber insurance) is recorded with its own `response_cost` and is allowed to
reduce the *impact side of the quantitative ALE model only* (section 5.4) — it never zeroes out or
reduces the qualitative `ResidualExposure` computed above, because the underlying threat and
vulnerability are unchanged; only who financially absorbs the consequence has changed.

---

## 3. Risk appetite vs. risk tolerance (NIST IR 8286 / 8286B)

- **Risk appetite** = a broad, qualitative statement set once by the founders/leadership, e.g.: *"We
  accept moderate operational risk to move fast, but we have near-zero appetite for risks that expose
  raw customer financial data or violate a legal notification deadline."* Stored once per company
  profile, not per risk.
- **Risk tolerance** = a measurable numeric threshold applied to every individual risk's residual
  exposure, derived from the appetite statement. This is what the app actually computes against.

### Default tolerance bands for a pre-seed/seed fintech (1–25 exposure scale)

| Residual exposure | Band | Meaning / default action |
|---|---|---|
| 1–4 | **Within appetite** | Accept. No POA&M entry required; review at next quarterly cycle. |
| 5–11 | **Within tolerance, watch** | Accept or mitigate opportunistically. No mandatory POA&M, but flagged in the UI as a candidate for the Top 10 action list if effort/cost is low. |
| 12–16 | **Above tolerance — action required** | Must have a documented response (mitigate/transfer/avoid — accept requires an explicit, logged exception with an owner's sign-off). **Generates a POA&M entry** (section 6). |
| 17–25 | **Urgent — above appetite** | Same as above, plus flagged as urgent in the UI (e.g., red banner, sorted to top of Top 10 actions) and the default assumed response is mitigate, not accept. **Generates a POA&M entry** with a short default due-date window (section 6.3). |

**NIST IR 8286 reasoning behind these specific cut points:**

- The 1–25 range is a direct consequence of the 1–5 × 1–5 scale chosen in section 1, so the four bands
  are simply a quartered 5×5 matrix — the standard heat-map shape NIST IR 8286Ar1 and CISSP Ch. 2 both
  use for illustration, just with numeric bounds attached so the app can compute them instead of a
  human eyeballing a colored grid.
- The **12–16 cut** is deliberately set at the point where *either* likelihood or impact alone is already
  "Likely/Major" (4) and the other is at minimum "Possible/Moderate" (3) — i.e., 4×3=12 is the lowest
  exposure score reachable by combining one clearly elevated factor with one merely-plausible factor.
  Below that line, at least one factor must be genuinely low for the product to stay under 12, which is
  a defensible place to say "this no longer needs an immediate forced decision."
- The **17–25 ("urgent") band** starts at 17 because the only ways to reach it are two factors both at
  4, or any combination including a 5 — i.e., urgent is reserved for risks where something is already
  rated *Likely/Almost-certain* **and** *Major/Severe* at the same time, not merely "both moderately
  elevated." This intentionally keeps the urgent band small and credible (a Top 10 list where everything
  is "urgent" stops being useful to a 5-person team).
- NIST IR 8286 itself does not mandate specific numeric cut points — it only requires that *exposure be
  compared against a documented tolerance* and that the comparison drive a response decision. The bands
  above are this project's documented, defensible choice for a company this size, consistent with that
  requirement, and are designed to be edited later per-company if a founder wants a stricter or looser
  appetite (a configuration hook, not a hardcoded one, when implemented in C#).

A startup may override the band *thresholds* (not the formula) in its profile if its appetite statement
says otherwise — e.g., a lending startup handling larger loan amounts might lower the 12 cut to 9. The
default bands above are what ships without customization.

---

## 4. POA&M generation rules (NIST IR 8286 / IR 8286Ar1 practice, adapted for a tiny team)

### 4.1 Trigger rule — exactly when a POA&M entry is created

A POA&M entry is generated **per risk**, automatically, when and only when:

```
ResidualExposure >= 12   (i.e., the risk lands in the "Above tolerance" or "Urgent" band, section 3)
```

AND at least one of that risk's `mitigating_controls` has an assessment answer other than `Yes` (if
every mitigating control is already `Yes`, the exposure would have already dropped below 12 by
construction of the formula in section 2 for every risk currently in this library — this condition is
listed for completeness/defensiveness in case future risk weights don't sum close enough to 1.0 to
guarantee that).

A POA&M entry is **closed automatically** (status → `Closed`, closed-date stamped) the next time the
assessment is recomputed and that risk's `ResidualExposure` falls back under 12 — i.e., POA&M lifecycle
is driven by re-answering the assessment, not by manual closure, though a human can still override status
(see 4.2 `Status`).

One risk → at most one open POA&M entry at a time (not one per weak control) — NIST's POA&M is a
plan to close a *weakness*, and the weakness here is the residual exposure of the risk as a whole, even
if multiple controls each contribute to it.

### 4.2 POA&M entry fields

Adapted from the NIST POA&M field set (tasks / resources required / milestones / scheduled completion
dates, tied back to the CSRR's Risk Response Description field per NIST IR 8286) and scaled down for a
team of 2–15 people:

| Field | Type | Generation rule |
|---|---|---|
| `Id` | string | `POAM-{RiskId}-{sequence}`, e.g. `POAM-RISK-AC-01-01`. Sequence increments if the same risk is reopened after a prior POA&M was closed. |
| `RiskId` | string (FK) | The triggering risk's id from `data/risks/*.yaml`. |
| `WeaknessDescription` | string | Auto-filled from the risk's `title` + the list of controls currently answered `No`/`Partial`/`Unanswered`, e.g.: *"Stolen or guessed password takes over an account (no MFA) — AC-01 (MFA enforced for all privileged/admin accounts) is currently: No."* Editable by the user afterward. |
| `RecommendedControls` | list of control ids | All `mitigating_controls` for the risk that are not already `Yes`/`NotApplicable`, sorted by `weight` descending — gives the user the highest-leverage action first. |
| `ResourcesRequired` | string | Auto-suggested from the top recommended control's `effort` and `cost` fields (e.g., "Effort: low, Cost: free" from AC-01), editable free text — this is intentionally a suggestion, not computed money, because true resourcing is a human judgment this hub should not fake. |
| `Owner` / `PointOfContact` | string | Defaults to the company's named security owner (the answer captured by control `GOV-02`) if set; otherwise null and flagged in the UI as "assign an owner" — a POA&M with no named owner is itself a finding worth surfacing. |
| `Milestones` | list of (description, target date) | Minimum one milestone auto-generated per recommended control: *"Implement {control.title}"*. A team can add sub-milestones; not required to. |
| `ScheduledCompletionDate` | date | Auto-suggested default, based on the band from section 3: **Urgent band → today + 30 days; Above-tolerance band → today + 90 days.** Editable. This mirrors NIST's scheduled-completion-date field while giving a startup-sized team a sane starting point instead of a blank field. |
| `Status` | enum: `Open`, `InProgress`, `Overdue`, `Closed`, `AcceptedException` | `Open` on creation. `Overdue` auto-set if `ScheduledCompletionDate` has passed and status is still `Open`/`InProgress`. `Closed` auto-set per 4.1. `AcceptedException` is the only status a human sets manually — it represents a documented leadership decision to accept a risk above tolerance anyway (must capture `ExceptionApprovedBy` and `ExceptionRationale`, satisfying the "explicit, logged exception" requirement from section 3's 12–16 band). |
| `ExceptionApprovedBy` / `ExceptionRationale` | string, nullable | Required only if `Status = AcceptedException`; null otherwise. |
| `CreatedDate` / `LastUpdatedDate` / `ClosedDate` | date, nullable | Standard audit trail fields — also satisfies this project's own "audit log of sensitive actions" security-by-design rule from `CLAUDE.md`. |

### 4.3 Why this is intentionally smaller than a federal POA&M

A federal POA&M (per NIST SP 800-18 lineage) typically also tracks milestone-level sub-status, resource
cost in dollars, and a formal risk-acceptance workflow across multiple approvers. For a 2–15 person
startup this is overhead with no payoff: one owner, one plan, one due date, and a single "accepted
exception" escape hatch for when leadership genuinely decides to take the risk — covers the same
governance intent (a tracked plan with accountability and a date) without requiring a GRC team that
does not exist at this company stage.

---

## 5. Quantitative mode (optional, separate from the qualitative 1–5 register above)

This section exists because the risk-analyst brief requires AV/EF/SLE/ARO/ALE formulas to be available
for teaching, shown with a fintech numeric example, in code with unit tests — kept as its own mode so
it does not have to be forced into every risk in the qualitative library above.

```
AV  = Asset Value (dollars)
EF  = Exposure Factor (0.0–1.0, % of asset value lost if the risk materializes once)
SLE = AV × EF                                  (Single Loss Expectancy, dollars)
ARO = Annualized Rate of Occurrence (expected times per year)
ALE = SLE × ARO                                (Annualized Loss Expectancy, dollars/year)
ControlValue = ALE_before − ALE_after − AnnualControlCost
```

**Fintech example — RISK-AC-01 (no MFA on admin accounts), before/after MFA:**

- `AV` = $400,000 (estimated cost of a confirmed admin-account takeover: incident response, legal,
  notification, and customer-trust/churn impact for a seed-stage processor of payment data).
- `EF_before` (no MFA) = 0.60 → `SLE_before = 400,000 × 0.60 = $240,000`.
- `ARO_before` (no MFA, admin accounts internet-reachable) = 0.40 (estimated once every 2.5 years, i.e.
  a startup-scale admin surface, not a bank's).
- `ALE_before = 240,000 × 0.40 = $96,000/year`.
- After enforcing MFA (`AC-01 = Yes`): `EF_after = 0.60` (unchanged — if the control fails, the loss is
  just as bad), `ARO_after = 0.04` (estimated 10x reduction in successful-takeover rate — MFA blocks the
  credential-theft path, not every path).
- `ALE_after = 400,000 × 0.60 × 0.04 = $9,600/year`.
- `AnnualControlCost` (TOTP MFA via existing Identity provider) ≈ $0 hard cost, say $1,200/year in admin
  time to roll out and support.
- `ControlValue = 96,000 − 9,600 − 1,200 = $85,200/year` — a clearly positive-value control, which is
  exactly why AC-01 also carries the highest inherent qualitative exposure (25/25) in section 1: the two
  models agree on priority even though they use different math.

### 5.1 Three-point estimates and Monte Carlo (teaching mode)

For a given risk, instead of one AV/EF/ARO triple, capture **min / most likely / max** for each input
(a PERT-style three-point estimate, standard in CISSP Ch. 2 and common quantitative-risk practice). A
simple PERT expected value:

```
Expected = (Min + 4 × MostLikely + Max) / 6
```

**Example (AV for RISK-DAT-02, stolen/leaked unencrypted customer database):**
Min = $50,000 (small incident, few records), MostLikely = $400,000, Max = $2,500,000 (large-scale
breach with regulatory fines).
```
Expected AV = (50,000 + 4 × 400,000 + 2,500,000) / 6 = (50,000 + 1,600,000 + 2,500,000) / 6
            = 4,150,000 / 6 ≈ $691,667
```
An optional Monte Carlo simulation (N runs, sampling each of AV/EF/ARO from a triangular distribution
built off its min/most-likely/max, computing ALE per run, and reporting the resulting ALE distribution
and percentiles) is a teaching add-on, not required for the MVP — flagged here so the C# service
signature can accept an optional `simulationRuns: int?` parameter later without changing the core ALE
calculation.

---

## 6. BCP/DRP metrics per critical process (CISSP Ch. 3)

Tracked per critical process (e.g., *payment processing*, *KYC onboarding*), independent of the risk
register above but feeding the Resilience-category risks (RISK-RES-01/02):

```
MTD = Maximum Tolerable Downtime — the longest the process can be down before the damage becomes
      unacceptable to the business (set by business impact analysis, not IT).
RTO = Recovery Time Objective — the target time to restore the process, set by IT/engineering.
RPO = Recovery Point Objective — the maximum acceptable data loss, measured in time (e.g., "we can
      lose up to 15 minutes of transaction data").

Validity check: RTO must be strictly less than MTD.  (RTO < MTD)
```

**Fintech example:**

| Process | MTD | RTO | RPO | Valid? |
|---|---|---|---|---|
| Payment processing | 4 hours | 2 hours | 5 minutes | Yes — 2h < 4h |
| KYC onboarding | 24 hours | 8 hours | 1 hour | Yes — 8h < 24h |
| Internal analytics dashboard | 72 hours | 96 hours | 24 hours | **No** — 96h > 72h: recovery plan does not actually meet the business requirement; this should itself generate a POA&M-style finding even though it isn't one of the 21 risks in `data/risks/`. |

---

## 7. Full worked example end to end (one risk, one control, answered No then Yes)

**Risk:** `RISK-AC-01` — "Stolen or guessed password takes over an account (no MFA)."
`InherentLikelihood = 5`, `InherentImpact = 5` → `InherentExposure = 25`.
Single mitigating control: `AC-01`, `weight = 1.0`.

**Step 1 — assessment answer = `No`:**
```
r = 0.00  (per section 2.3 table)
ControlReduction = 1.0 × 0.00 = 0.00
ResidualLikelihoodFactor = 1 − 0.00 = 1.00
ResidualLikelihood = round(5 × 1.00) = 5
ResidualImpact = 5 (unchanged)
ResidualExposure = 5 × 5 = 25
```
Band lookup (section 3): 25 falls in **17–25 → Urgent, above appetite.**
POA&M trigger (section 4.1): `25 ≥ 12` and `AC-01 ≠ Yes` → **POA&M entry created.**
- `WeaknessDescription`: "Stolen or guessed password takes over an account (no MFA) — AC-01 (MFA
  enforced for all privileged/admin accounts) is currently: No."
- `RecommendedControls`: [`AC-01`]
- `ResourcesRequired`: "Effort: low, Cost: free" (from AC-01's metadata in `data/controls/access.yaml`)
- `ScheduledCompletionDate`: today + 30 days (Urgent band default)
- `Status`: `Open`

**Step 2 — same control re-answered `Yes` (MFA rolled out):**
```
r = 1.00
ControlReduction = 1.0 × 1.00 = 1.00
ResidualLikelihoodFactor = 1 − 1.00 = 0.00
ResidualLikelihood = max(round(5 × 0.00), 1) = max(0, 1) = 1   (floor applied, section 2.4)
ResidualImpact = 5 (still unchanged — impact never moves)
ResidualExposure = 1 × 5 = 5
```
Band lookup: 5 falls in **5–11 → Within tolerance, watch.**
POA&M lifecycle (section 4.1): `5 < 12` → the existing `POAM-RISK-AC-01-01` entry is **auto-closed**
(`Status → Closed`, `ClosedDate` stamped to the recompute date). The risk itself is **not deleted** from
the register — NIST IR 8286 treats the register as a living record of *all* identified risks, scored at
their current residual state, not just the open findings; `RISK-AC-01` simply now shows `ResidualExposure
= 5` with its one control at `Yes`, which is the expected steady-state entry for a well-controlled risk.

This example demonstrates every formula in sections 2–4 executing against one real row, and is the
reference case the forthcoming C# unit tests should reproduce exactly (same inputs → same `25` and `5`
outputs) before any new risk or weighting is trusted.
