# Boo pipeline principles

**Read [KANBAN.md](KANBAN.md) first**, before starting work. Check the active sprint and your assignment.
When the state changes, update your lane and handoff with the exact revision, evidence, blocker and next action.
Read-only reviewers send the update to the board keeper. Keep other lanes and frozen tables intact.

Set by Vikas on 14 Nov 2026, updated 25 Dec 2026.
The detailed, enforced rules are in `HANDOFF.md` section 5 and `docs/quality/RULES.md`. This page is the "why"
behind them. When a rule and this page seem to disagree, ask; never pick the looser reading.

1. **Lock the inner loop before speeding up shipping.** Static analysis, type checks, tests, and formal checks
   (property tests, model checks) where a bug costs most. Automation must not produce slop.
2. **No fake greens.** Never weaken a test, an oracle or a gate to make CI pass. Never hide a failure with a skip,
   a retry or `continue-on-error`. Old green evidence never proves a new head SHA.
3. **Test what the user sees,** not implementation details. The end-to-end path is real: GitHub `windows-latest`,
   FlaUI on the published `Boo.exe`, and the cheapest real OpenAI model.
4. **GPT-6.3 Astra only** (ChatGPT/Codex only, zero Claude). Use separate fresh Astra threads for building
   and independent verification. Zero shared conversation context, no forks or copied builder reasoning.
   Start the verifier from the brief, repository, exact base/head and raw artifacts. Never grade your own work.
   Every commit message, PR body, review and handoff report ends with the actual lane and model on a separate
   line, for example `Lane: Lane-3 | Model: codex/gpt-6.3-astra`. Keep exact-SHA verdict lines intact above it.
5. **Every claim has a label:** CONFIRMED (with evidence), REPORTED, or UNVERIFIED. Every PR has an evidence table
   with run links (`scripts/quality/pr_evidence.py`, BOO-EVID-001).
6. **Encode lessons in structure.** When the same mistake happens twice, add an automatic check (a lint rule, a test
   or a CI gate) so it cannot happen a third time.
7. **Fix root causes, not symptoms.** Small, verifiable PRs, one concern each. Don't open a PR that touches files an
   open PR already changes.
8. **Phase gates are hard.** A phase's PRs merge only after the previous phase gate passed. Releases, tags, the
   installer, signing, auto-update and PR #3 (`lane/face` → `main`) are Vikas's alone.
9. **Never print keys** (names only), and never touch or capture Vikas's real screen or desktop.
10. **The pipeline learns.** Record decisions in `docs/decisions/<pr>-<slug>.md` and status in
    `docs/handoff/<pr>.md`. Leave the shared tables frozen.

11. **Act inside the rules; escalate only what is Vikas's.** No agent waits for a go on work the rules already allow.
    Escalate and wait only for: release, tags, installer, signing or #3; spend that would cross a cap; loosening a
    gate or test; a product decision with no rule. When unsure, take the safer reversible option and record it in
    a decision fragment.

## Rule 0e · Isolate

Fetch `origin/lane/face`. Start each change in a fresh worktree on a new branch cut directly from that tip.
Before editing, check `git status --short --branch` and `git rev-parse HEAD origin/lane/face`. The tree must be
clean and the SHAs equal. Stop on a mismatch and preserve existing work. Target `lane/face`. Never stack on
another lane or PR without explicit approval from Vikas recorded on the PR.

## Before opening a PR

Run one deterministic command on a clean committed head. It must fail on the first failed check. Give the
verifier the command, inputs, base and head SHAs, exit code and output. Repeat on each new head. For example,
from the repo root in PowerShell with Python and the pinned CI requirements installed, run this block as one
command for a docs change. Use the fetched base and keep the same SHA for reproduction.

```powershell
& {
    $changes = git status --porcelain
    if ($LASTEXITCODE -or $changes) { throw 'A clean worktree is required' }
    $base = git rev-parse --verify origin/lane/face
    if ($LASTEXITCODE) { throw 'Missing integration base' }
    git rev-parse HEAD
    if ($LASTEXITCODE) { throw 'Missing head' }
    Write-Output "Base $base"
    git diff --check "$base...HEAD"
    if ($LASTEXITCODE) { throw 'Diff check failed' }
    foreach ($check in @(
        'scripts/test_oracle.py'
        'scripts/test_gate.py static'
        'scripts/quality/ratchet.py'
        'scripts/quality/doc_fragments.py assemble --out artifacts/fragments.md'
        "scripts/quality/test_guard.py --base $base --head HEAD"
        "scripts/quality/key_scan.py --diff $base"
    )) {
        $parts = $check.Split(' ')
        python -I @parts
        if ($LASTEXITCODE) { throw "$check failed" }
    }
}
```

After GitHub assigns the PR number, add its fragments and run
`python -I scripts/quality/doc_fragments.py check --base origin/lane/face --pr <number>` on the committed head.
For code changes include the affected deterministic build and tests in the same command. Existing CI and live gates
still apply.

## Independent review and UI proof

- Every finding needs a concrete reproduction (revision, steps, expected and observed output) or a failing test
  with its command and failure. Keep unconfirmed questions separate. Recheck the fix against that same case.
- For UI changes drive the published `Boo.exe` with FlaUI on GitHub-hosted Windows before and after. Use the same
  journey, inputs and display settings on base and head. Link both SHAs, runs, screenshots and behavior logs.
  Inspect the images and describe what changed on screen and in response to input. Use real OpenAI for AI paths.
  Missing proof is **UNVERIFIED**. Report a blocked live run as **BLOCKED** and name the blocker.

## Limits

- OpenAI live-test spend: at most $10 a month, cheapest models. Near the cap: pause live tests and escalate.
- GitHub spend: $0 (public repo, hosted runners only).
- Spare agent capacity goes to quality, in this order: the full-app E2E (#54) honestly green; crash-and-reopen; the
  first real daily sentinel result; mutation testing and app exploring on merged code; turning repeated mistakes
  into automatic checks; then the next phase items. Spare capacity is never a reason to break a limit above.

## How merges happen

A PR into `lane/face` merges by GitHub auto-merge only when all required CI checks pass on its current head, it is up
to date with `lane/face`, and the independent Astra verifier in Codex has set `codex-verified` on that exact head after
checking gates 1 to 7 (QA PASS, all checks green, real AI round trip, red-proof for new checks, mutation report for
app code, independent Astra review PASS, handoff and decision fragments updated). Every new head needs a fresh status.
