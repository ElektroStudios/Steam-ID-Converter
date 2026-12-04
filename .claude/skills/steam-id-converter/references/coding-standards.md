# Coding standards and engineering discipline

## 1. General rules (all languages)

- Follow the actual language, version, framework and repository conventions; use idiomatic constructs rather than translating VB.NET style mechanically to another language. Match existing names, formatting, file organization and public contracts. Preserve encoding, BOM and line endings of existing files; use repository settings for new files. Avoid whole-file reformatting.
- Use English identifiers, comments, documentation, user-facing strings and diagnostics unless the project intentionally localizes them. Describe non-obvious intent and constraints rather than restating the code. Keep documentation consistent with behavior.
- Inspect callers, interfaces, inheritance, resource ownership, persistence formats, threading, cancellation, UI state and affected tests before changing behavior. Correct defects at their source; prefer a common fix to duplicated patches when semantics genuinely match. Do not remove working behavior to work around an undiagnosed defect.
- Validate real preconditions early, before partial mutations or expensive work. Use appropriate exceptions and meaningful parameter names; do not hide invalid input with silent returns or substitute defaults. A documented no-op, optional reference, cancellation or empty result can be a valid contract. Avoid redundant validation and speculative checks unsupported by the contract.
- Keep deterministic behavior, stable ordering where meaningful, clear ownership, bounded resource consumption and predictable cleanup. Dispose resources on every path; do not leak handles, streams, subscriptions, timers or temporary files. Use `Finally`/context managers or equivalent. Keep exception handling specific, preserve stack traces, and never catch-and-ignore genuine errors.
- Avoid recursion for potentially unbounded traversals; use an explicit stack/queue. Avoid unnecessary allocations, repeated enumeration, reflection and LINQ in hot paths. Preserve culture, comparison and numerical semantics when optimizing; benchmark before claiming a measurable improvement.
- Do not introduce needless dependencies, breaking API changes, broad refactors or analyzer suppressions. Fix applicable analyzer findings without weakening the rules; preserve legitimate existing narrowly scoped suppressions. If a new suppression is genuinely required (e.g. intentional negative fixture), justify it and keep its scope minimal.
- Protect credentials and private data; never hardcode tokens, passwords or personal paths. Use appropriate secure storage, parameterized queries, safe paths and input validation. For destructive filesystem/data operations, validate targets, preserve user data, and design recovery appropriate to the task. Avoid irreversible actions by default.

## 2. VB.NET defaults (only for VB.NET)

These are the owner's standing general conventions, not rules specific to an individual repository. Apply them to new or changed VB.NET code unless explicit user instructions or a more specific repository contract override them. Do not silently downgrade them to optional suggestions. Do not mechanically impose them on other languages or rewrite unrelated legacy code.

### File organization

- Start new hand-written VB files with:

```vb
#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region
```

- Then `#Region " Imports "`, grouped System, then Microsoft, then third-party, then project, then test framework, with a blank line between groups. Omit empty groups and the Imports region when no imports are needed.
- Then the type, wrapped in its own `#Region`. Follow the region layout of neighbouring files. Preserve generated-file conventions and existing public declarations.

### Types and conversions

- Declare every variable, field, lambda parameter and return value with an explicit type. Never `Dim x = …`. Explicitly type method parameters and For Each iteration variables too.
- Make every conversion explicit (`DirectCast`, `TryCast`, `CType`, `CInt`…), chosen by the real type contract. Do not use a cast to conceal an incompatible type, truncate a pointer, or introduce overflow.
- Use `NameOf` for parameter and member names.

### Strings

- Use `$"..."` interpolation, never `&` concatenation for ordinary string construction, and `StringBuilder` for repeated concatenation. Preserve constant expressions and exact output contracts where interpolation is not legal or changes semantics; explain any exception rather than breaking compilation.
- Pass an explicit `StringComparison`/`StringComparer` to every comparison, search and string dictionary when the operation supports one. Select the comparison according to the real contract (ordinal for identifiers where appropriate, culture-aware for deliberate linguistic sorting). On a target without the relevant overload, use an equivalent supported operation rather than silently changing comparison semantics. Apply the same discipline to string sets and lookup keys.

### Enums and classes

- `<Flags>` enums use bit shifts: `1 << 0`, `1 << 1`, `1 << 2`, …, never literal single-bit values. Use the correct underlying type, e.g. `1UL << n` for ULong; zero and composite aliases retain their meaning. Native constants and existing public values must remain ABI-compatible.
- Give every class an explicit constructor. Static-only classes get a `Private Sub New()` unless a `Module` fits better. Preserve constructor accessibility and inheritance/serialization contracts; do not add redundant constructors to generated files.
- Make new classes not designed for inheritance `NotInheritable`. Never seal an existing extension point.

### Fail fast

- `Throw New ArgumentNullException(NameOf(x))` and its relatives (`ArgumentException`, `ArgumentOutOfRangeException`, `InvalidEnumArgumentException` as appropriate). Validate the actual contract, before mutations or expensive work.
- `If x IsNot Nothing Then …` that silently skips work when `x` should never be `Nothing` is forbidden. A truly optional value, expected lifecycle state (including virtual calls from base constructors), cancellation or documented no-op is not a redundant null guard. Never remove a necessary lifecycle check just to satisfy this rule.

### Async

- Every `Await` in library or non-UI code ends with `.ConfigureAwait(False)` when supported by the awaitable. Code that must resume on the UI thread or maintain a required STA/synchronization context keeps its context or marshals explicitly. Respect the test runner's actual context requirements.
- `Task.Yield()` has no `ConfigureAwait`. Never invent unsupported APIs; any necessary exception to the default must be justified by the actual continuation contract.

### Loops

- Loops over `GetFiles`/`GetDirectories`/`EnumerateFiles`/`EnumerateDirectories`, and other long-running loops in Windows desktop code, call `Thread.CurrentThread.Join(0)` inside the loop as the owner's established convention for mitigating `ContextSwitchDeadlock` in STA code. Preserve this pattern where applicable.
- `Join(0)` is not a general deadlock cure, asynchronous yield or replacement for background work. On STA it can pump COM and SendMessage traffic, so assess reentrancy, locks and partially-mutated state before using it. In contexts where pumping is unsafe or irrelevant (e.g. non-STA compute loops, non-Windows projects, or synchronization-critical sections), use the appropriate safe design and disclose the justified exception. Do not add `Application.DoEvents()` as a substitute.
- Avoid recursion for potentially unbounded traversal: prefer an explicit stack/queue. Avoid LINQ and avoidable allocations in hot paths; prefer explicit typed loops. Do not claim performance gains without evidence.

### Formatting and encoding

- Use four-space indentation. Preserve existing region structure, spacing and formatting conventions.
- New `.vb` files: UTF-8 **with BOM**, **CRLF**, unless the repository or neighbouring files specify otherwise. A repository with an intentional UTF-8 without BOM/LF policy retains that policy. Never change an existing file's encoding or line endings as an incidental edit; an explicit encoding-conversion task is the exception.

## 3. XML documentation format (VB.NET)

### Coverage

- Microsoft-style English XML docs on **every** new or changed member, private ones included: fields, constants, structure fields, P/Invoke declarations and their parameters, as well as types, enum members, constructors, properties, events and methods.
- Order: `<summary>`, `<param>`, `<returns>`, `<exception>`, `<remarks>` as they apply. Use `<typeparam>` and `<value>` when applicable to the actual declaration; never invent parameters or return values.
- Constructors use the standard texts:
  - `Initializes a new instance of the <see cref="T"/> class.`
  - `Prevents a default instance of the <see cref="T"/> class from being created.` for private constructors preventing instantiation.

### Placement and layout

- Exactly one `<summary>` per member. Never separate a doc block from its declaration (including its associated attributes).
- An empty section stays on one line: `''' <exception cref="X"></exception>`. Never write a multi-line empty section. Prefer a meaningful verified description to an empty placeholder; do not invent an exception just to add a section.
- `<exception>` tags are grouped with no blank `'''` lines between them, with one `'''` separator before the group and none left dangling before the declaration.
- Blank `'''` lines have no trailing space. No decorative dashed lines inside XML documentation. Keep XML valid and use the exact member/parameter names.

### Content

- Escape `&` (`&amp;H8000`), and escape other XML-sensitive characters where required.
- Document every exception you throw, and invent none: do not guess conditions you did not verify. Explain the real preconditions, behavior and ownership rather than merely repeating the implementation.

## 4. Project target

- Use the APIs available to the actual `net8.0-windows` target. Both projects use an empty root namespace and explicit VB namespaces. Preserve XAML class names and generated partial types.
- Preserve WPF dispatcher affinity. Keep operations that require the STA on that thread. Stop timers and release subscriptions when their owner closes. Avoid nested message pumps in selection, layout and validation events.
- Use WPF resource dictionaries, templates and dependency properties. WinForms designer, GDI painting and native handle recreation conventions belong to the archived application. Review [WPF layout and interaction](wpf-ui.md) before changing controls.
- Keep generated settings code separate from handwritten initialization. Do not edit generated build intermediates.
- A build cannot establish rendering quality. Report theme, scaling and interaction checks separately.

## 5. Scripts and console tools

### Automate repetitive work

- For repetitive or bulk work (many files, batch renames, audits, data extraction, preparing light input for an AI), deliver a ready-to-run script instead of describing the steps or merely offering to automate them. Use safe literal paths, deterministic outputs, validation and explicit error reporting. Do not execute destructive operations without authorization.

### Language order

1. PowerShell 5.1: use `-LiteralPath` for paths wherever the cmdlet supports it, and end with `PAUSE` for interactive execution. Provide a `-NoPause` switch when the script is also used by an agent, CI or other unattended execution. If a cmdlet has no literal-path parameter, use an appropriate literal-safe API (e.g. `System.IO.Directory.CreateDirectory`) rather than interpreting brackets as wildcards.
2. VB.NET console: for complex parsing, Roslyn or Win32. End with a message and `Console.ReadKey()` for interactive utilities. Use the target's actual API set and the strict VB conventions above.
3. Batch: only for trivial one-liners, ending with `PAUSE` for interactive use.

### Console tools

- Every newly written interactive console utility pauses at the end. For existing CLI contracts, piped/redirected input, automation, CI and non-interactive use, provide an explicit no-pause mode or omit the pause where it would block the documented workflow. Do not add an unconditional pause to a scriptable production CLI or change its exit-code contract.
- Human-facing file sizes are shown the way Explorer shows them (`StrFormatByteSizeW` on Windows), never as raw bytes by default. Preserve actual byte counts for machine-readable output, exact thresholds, diagnostics, comparisons or an explicit user request. On another platform, use an appropriate equivalent rather than inventing Win32 support. Verify the actual P/Invoke signature, units and native buffer capacity.

## 6. Checked arithmetic

VB narrowing conversions can throw. Validate unsigned ranges before subtraction or conversion. Widen byte operands before arithmetic and check the result before narrowing. Keep SteamID64 calculations in exact unsigned integers.
