# C# & .NET Coding Standards, Best Practices, and DoD/Navy Compliance Guide

A curated reference of actively maintained C#/.NET guidelines, automated tooling, and government/DoD/Navy security standards—including the **strengths and weaknesses** of each.

> **Clearing up a common myth:** Microsoft did **not** stop updating its C#/.NET guidelines. Older MSDN pages were retired, but the official guides are actively maintained on **Microsoft Learn** (open-source in `dotnet/docs`) and—more importantly—are now **built directly into the .NET SDK compiler** via Roslyn analyzers and `.editorconfig`.

---

## At-a-Glance Comparison

| Resource | Focus | Maintained By | Automatable? | Best For |
| :--- | :--- | :--- | :--- | :--- |
| **Microsoft C# Coding Conventions** | Naming, syntax, formatting | Microsoft | Yes (`.editorconfig` + `IDE*` rules) | Baseline team style guide |
| **Framework Design Guidelines (3rd Ed. / Learn)** | Public API & library design | Microsoft | Partially (`CA*` analyzers) | Designing reusable libraries & shared SDKs |
| **`dotnet/runtime` Coding Style** | Strict internal C# style | .NET Team | Yes (`.editorconfig`) | Teams wanting a concrete, battle-tested `.editorconfig` |
| **Dennis Doomen's C# Coding Guidelines** | Clean code, architecture, maintainability | Community | Partially (Roslyn / Sonar) | Day-to-day enterprise app standards |
| **David Fowler's Async Guidance** | `async`/`await` & threading pitfalls | Microsoft (.NET Architect) | Partially (Analyzers) | Preventing deadlocks & thread-pool starvation |
| **Built-in .NET Analyzers (`CA*`/`IDE*`)** | Design, perf, security, style | Microsoft | **Yes (in-build)** | Zero-dependency baseline enforcement |
| **SonarQube / `SonarAnalyzer.CSharp`** | Bugs, code smells, security hotspots | SonarSource | **Yes (IDE + CI)** | DoD/Navy CI/CD quality gates & STIG mapping |
| **DISA ASD STIG** | DoD application security controls | DISA | Partially (SAST + manual checklist) | Authority to Operate (ATO) compliance |
| **NIST SSDF (SP 800-218)** | Secure SDLC & supply chain | NIST | Process + CI gates | Federal secure development attestation |
| **FIPS 140-3 (in .NET)** | Validated cryptography | NIST / OS Crypto | Partially (OS policy + analyzers) | Protecting CUI / classified / DoD data |
| **OWASP ASVS & .NET Cheat Sheets** | Practical web/app security | OWASP | Partially (SAST/DAST) | Translating STIG rules into C# code |

---

## Layer 1: C# Style, Naming & API Design Guidelines

### 1. Microsoft C# Coding Conventions & Identifier Naming Rules
* **Links:**
  * https://learn.microsoft.com/dotnet/csharp/fundamentals/coding-style/coding-conventions
  * https://learn.microsoft.com/dotnet/csharp/fundamentals/coding-style/identifier-names
* **What it covers:** `PascalCase` vs `camelCase`, `_camelCase` private fields, `s_` static fields, `I`-prefixed interfaces, `Async` method suffixes, `var` usage, layout, and modern C# syntax.
* **Strengths:**
  * Official, free, actively updated for every C# release (records, primary constructors, file-scoped namespaces, etc.).
  * Directly aligned with Visual Studio defaults and `.NET` `IDE*` analyzer rules.
  * Easy to onboard new hires—virtually every C# developer already expects these conventions.
* **Weaknesses:**
  * Intentionally lightweight; focuses on syntax and naming rather than architecture or security.
  * Leaves several style choices optional (e.g., `var` vs explicit types), so teams still need to lock down preferences in `.editorconfig`.

### 2. Microsoft .NET Framework Design Guidelines (Microsoft Learn & 3rd Edition Book)
* **Link:** https://learn.microsoft.com/dotnet/standard/design-guidelines/
* **Book:** *Framework Design Guidelines: Conventions, Idioms, and Patterns for Reusable .NET Libraries* (3rd Ed., Cwalina, Abrams, Barton)
* **What it covers:** Designing clean public APIs—class vs struct, interfaces vs abstract classes, events, exceptions, `IDisposable`, `Async` patterns, and `Span<T>`/`Memory<T>`.
* **Strengths:**
  * The gold standard for .NET API design; explains the *"why"* behind every rule (Do, Consider, Avoid, Do Not).
  * Directly backed by Microsoft's `CA*` (Code Analysis) rules built into the .NET SDK.
* **Weaknesses:**
  * Aimed primarily at **reusable library authors**, so some rules feel overly strict for internal line-of-business apps or microservices.
  * The printed book is updated only every several years (though the online Learn docs are updated continuously).

### 3. The `.NET Runtime` Team Coding Style (`dotnet/runtime`)
* **Link:** https://github.com/dotnet/runtime/blob/main/docs/coding-guidelines/coding-style.md
* **What it covers:** The exact coding style and `.editorconfig` rules used by Microsoft's own .NET runtime engineers.
* **Strengths:**
  * Concrete, opinionated, and proven at massive scale.
  * Comes with a real, copy-ready `.editorconfig` in the repository.
* **Weaknesses:**
  * Includes low-level performance conventions (`s_`, `t_` thread-static prefixes, Allman braces everywhere) that can feel rigid for standard enterprise web/desktop teams.

### 4. Dennis Doomen's C# Coding Guidelines
* **Link:** https://csharpcodingguidelines.com/
* **What it covers:** Naming, class/member design, exception handling, maintainability, SOLID pragmatism, and modern C# idioms.
* **Strengths:**
  * Widely regarded as the best independent, actively maintained C# best-practices guide for **application developers** (not just library authors).
  * Practical, concise, and opinionated—great for settling team debates during code reviews.
* **Weaknesses:**
  * Community-maintained (not an official Microsoft or DoD document), so some government QA teams prefer anchoring formal policy documents to Microsoft Learn first and citing this as supplemental guidance.

### 5. David Fowler's Async Guidance
* **Link:** https://github.com/davidfowl/AspNetCoreDiagnosticScenarios/blob/master/AsyncGuidance.md
* **What it covers:** Real-world `async`/`await` dos and don'ts (avoiding `.Result`/`.Wait()`, `async void`, thread-pool starvation, `CancellationToken` propagation, `SemaphoreSlim`, etc.).
* **Strengths:**
  * Written by a .NET Distinguished Engineer; prevents the most common production outages in modern .NET apps.
* **Weaknesses:**
  * Narrowly focused on async/threading—must be paired with a broader style and security guide.

---

## Layer 2: Automated Enforcement (Modern .NET Tooling)

In modern .NET, the best coding standard is one the **compiler enforces automatically** so code reviews focus on logic and security rather than nitpicking formatting.

### 1. Built-in .NET Roslyn Analyzers + `.editorconfig`
* **How it works:** Built into the .NET SDK—zero third-party NuGet packages required (huge plus for **air-gapped / restricted Navy networks**).
* **Strengths:**
  * Free, first-party, works offline in Visual Studio, Rider, VS Code, and CI (`dotnet build`).
  * Covers design, reliability, performance, **and security** (`CA2100` SQL injection, `CA3075` XML XXE, `CA5350`/`CA5351` weak crypto like MD5/SHA1/DES, `CA2300` unsafe deserialization).
  * Can promote specific rules to build **errors** via `.editorconfig` or `<TreatWarningsAsErrors>`.
* **Weaknesses:**
  * Not a full replacement for enterprise SAST tools required for DoD ATO (e.g., Fortify, Checkmarx, SonarQube).
  * Turning on `latest-all` on a legacy codebase can produce thousands of warnings unless rolled out incrementally.

### 2. SonarQube / `SonarAnalyzer.CSharp`
* **Strengths:**
  * Very common across DoD/Navy software factories; maps findings directly to **OWASP Top 10, CWE, and DISA STIG** categories.
  * Catches deeper inter-procedural bugs, cognitive complexity, and security hotspots that basic Roslyn rules miss.
* **Weaknesses:**
  * Enterprise/Developer editions require licensing and server infrastructure (though the free `SonarAnalyzer.CSharp` NuGet package still provides strong local/CI rules).
  * Can generate false positives that require triaging/suppression workflows.

### 3. `Meziantou.Analyzer` & `CSharpier` (Community Tools)
* **Strengths:**
  * `Meziantou.Analyzer` catches subtle modern C# bugs (culture-sensitive string comparisons, async pitfalls, `CancellationToken` misuse).
  * `CSharpier` eliminates all formatting debates automatically (like Prettier for JS).
* **Weaknesses:**
  * Third-party NuGet packages—require approval/vetting before entering restricted DoD/Navy internal package feeds.

---

## Layer 3: Government, DoD & Navy-Specific Standards

For a **Navy / DoD organization**, style guides alone are never enough. Code must satisfy **Authority to Operate (ATO)** and Risk Management Framework (RMF) requirements.

### 1. DISA Application Security and Development (ASD) STIG
* **What it is:** The mandatory DoD security checklist for custom-developed applications (maintained by DISA).
* **Key .NET/C# areas it governs:**
  * Parameterized queries only (EF Core / `SqlParameter` — zero string-concatenated SQL).
  * No hardcoded credentials/secrets (use Key Vault / CyberArk / Managed Identity / environment config).
  * Strict input validation, output encoding (avoid `Html.Raw`), and CSRF protection.
  * Secure session/cookie flags (`HttpOnly`, `Secure`, `SameSite`) and explicit sign-out cleanup.
  * Custom error handling in production (no stack traces or framework version headers leaked).
  * Audit logging of security events (logins, failures, privilege changes) without logging PII/tokens.
  * Mandatory **SAST (static analysis)** and vulnerability remediation before release.
* **Strengths:**
  * The authoritative checklist your ISSO/AO will actually audit against for ATO.
  * Forces strong security hygiene across the entire application lifecycle.
* **Weaknesses:**
  * **Language-agnostic and bureaucratic**—it tells you *what* control is required, not *how* to write clean C#.
  * Some legacy checklist items feel dated for modern cloud-native / containerized .NET apps and require thoughtful interpretation with your ISSO.

### 2. NIST SSDF (SP 800-218 — Secure Software Development Framework)
* **Link:** https://csrc.nist.gov/projects/ssdf
* **What it is:** The federal baseline for secure software development (tied to federal supply-chain mandates and self-attestation).
* **Key .NET/C# tie-ins:**
  * **PW.4 (Reuse secure components):** Scan NuGet packages with `dotnet nuget audit` (built into .NET 8+) and generate an **SBOM** (CycloneDX / SPDX).
  * **PW.5 (Secure coding):** Enforce Roslyn security analyzers + SAST in CI.
  * **PS.3 (Artifact integrity):** Cryptographically sign assemblies/containers and lock NuGet feeds (`packages.lock.json` + NuGet package source mapping).
* **Strengths:**
  * Modern, risk-based, and directly aligned with DevSecOps pipelines.
* **Weaknesses:**
  * High-level process framework—provides zero C# syntax or API guidance.

### 3. FIPS 140-3 Cryptographic Compliance in .NET
* **Why it matters for Navy/DoD:** Required under NIST SP 800-171 / CMMC / DoD policy for protecting CUI and sensitive data.
* **Critical .NET technical details:**
  * **.NET does not ship its own FIPS module**—it delegates to the host OS:
    * **Windows:** Uses Windows CNG (`bcryptPrimitives.dll`). Test with Windows FIPS Group Policy enabled!
    * **Linux containers:** Uses the container's OpenSSL provider (e.g., RHEL / Iron Bank FIPS-enabled base images).
  * **Banned in C# code:** `MD5`, `SHA1` (for signatures), `DES`, `RC2`, `TripleDES`, and `System.Random` for security tokens.
  * **Approved in C# code:** `Aes.Create()`, `SHA256` / `SHA384` / `SHA512`, `HMACSHA256`, `RandomNumberGenerator` (for cryptographic randomness).
  * **Legacy trap:** Avoid `BinaryFormatter` (removed/obsolete in .NET 8–10) and legacy `*Managed` crypto classes (e.g., `RijndaelManaged`, `SHA256Managed`—use `Aes.Create()` and `SHA256.Create()` / static `SHA256.HashData()` instead).
* **Strengths:**
  * Built-in .NET `CA5350` / `CA5351` / `CA5379` analyzers catch most banned algorithms at compile time.
* **Weaknesses:**
  * Easy to pass unit tests on a developer's non-FIPS laptop and then crash at runtime in a FIPS-enforced Navy production environment if not tested with FIPS mode enabled.

### 4. OWASP ASVS & OWASP .NET Security Cheat Sheets
* **Link:** https://cheatsheetseries.owasp.org/cheatsheets/DotNet_Security_Cheat_Sheet.html
* **Strengths:**
  * Bridges the gap between abstract DISA STIG/NIST requirements and concrete C#/.NET code examples.
  * Actively maintained by security practitioners.
* **Weaknesses:**
  * Not an official DoD compliance standard on its own—use it as the *developer handbook* that helps you satisfy DISA ASD STIG.

---

## Recommended Practical Stack for a Navy / DoD .NET Team

Instead of writing a 100-page Word document nobody reads, adopt a **3-layer standard**:

1. **Written Baseline (2–3 pages max):**
   * Adopt **Microsoft C# Coding Conventions** + **Framework Design Guidelines** as the official team baseline (zero maintenance burden—Microsoft maintains it).
   * Reference **David Fowler's Async Guidance** for threading/async code.
   * Reference **DISA ASD STIG** + **OWASP .NET Security Cheat Sheet** for security controls.
2. **Automated Build Enforcement (Repo Root):**
   * Commit a shared **`.editorconfig`** and **`Directory.Build.props`** to every repo so every developer and CI build enforces the same rules—even in air-gapped environments:
     ```xml
     <Project>
       <PropertyGroup>
         <Nullable>enable</Nullable>
         <AnalysisLevel>latest-recommended</AnalysisLevel>
         <EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>
         <NuGetAudit>true</NuGetAudit>
         <NuGetAuditLevel>moderate</NuGetAuditLevel>
       </PropertyGroup>
     </Project>
     ```
3. **CI/CD Security & ATO Gates:**
   * Run `dotnet build` with Roslyn security analyzers (`CA53*`, `CA21*`, `CA30*`) set to `error` in `.editorconfig`.
   * Run `dotnet nuget audit` (against your internal vetted NuGet mirror) + SBOM generation.
   * Run your DoD-approved SAST scanner (e.g., SonarQube / Fortify / Checkmarx) mapped to **DISA ASD STIG**.
   * Test in a **FIPS-enabled** environment before staging/production.
