# Agent instructions for Boo (vikas53953/bluey)

**Read [docs/KANBAN.md](docs/KANBAN.md) first**, before starting any work. Check your lane, dependencies and
the current base. Follow [the pipeline](docs/PIPELINE_PRINCIPLES.md). At each change of state, update your lane
and handoff with the PR, exact revision, evidence, blocker and next action. Read-only reviewers report the update
to the board keeper without changing the head under review.

## GPT-6.3 Astra only · 25 Dec 2026

- ChatGPT/Codex only, zero Claude. Use separate fresh GPT-6.3 Astra threads for building and independent verification
  with zero shared conversation context. Never grade your own work. Give the verifier the task, SHA and raw evidence.
- **Rule 0e · Isolate.** Each change starts in a fresh worktree on a new branch cut directly from a freshly fetched
  `origin/lane/face`. Verify the clean tree and matching SHAs. Never stack without Vikas's explicit approval.
- Before opening a PR, run [one deterministic command](docs/PIPELINE_PRINCIPLES.md#before-opening-a-pr) on the
  committed head. Every review finding needs a concrete repro or failing test. UI changes need inspected real-app
  before/after visual and behavioral evidence at both SHAs.
- End every commit message, PR body, review and handoff report with `Lane: <lane> | Model: codex/gpt-6.3-astra`.
  Replace `<lane>` with your assignment, for example `Lane-3`. Keep machine-parsed verdicts on their own lines.

Boo is a .NET 10 / WPF Windows app: a hidden top-centre notch with eyes that wakes on hover or Ctrl+Alt+B, with typed
and voice chat, screen explain (pointer + ring), research with sources, permissioned actions with Undo, and focus
sessions. These rules apply to every agent working in this repository.

## Prove it works (non-negotiable)

**No feature or fix is "done", "fixed" or "working" without a LIVE run with evidence.**

1. **Live** = the published `Boo.exe`, driven like a user (FlaUI), nothing faked; a real AI provider with a real key
   for anything that uses AI. Mock runs (demo-ci, `tools/Boo.QaMockAi`) and unit tests are labelled **mock**: they are
   required gates, but never the proof that a user-facing AI feature works.
2. **Evidence** = screenshots + logs + a run link (or, for a local run, `artifacts/verify/<time>/summary.md` and the
   commit SHA). Look at the screenshots before claiming anything.
3. Every claim in a report or PR body is labelled **live / mock / manual / UNVERIFIED**. No run link = UNVERIFIED.
4. If the live run cannot happen (no key, no runner), report **BLOCKED** in plain words. Never green.
5. Codex/Astra reads [verify-boo](.claude/skills/verify-boo/SKILL.md) directly. CI uses that directory.
   What proves each feature:
   `docs/FEATURE_MAP.md`. When a feature changes, its map row and live journey change in the same PR, and
   `.claude/skills/verify-boo/scripts/Test-FeatureMap.ps1` must pass.

## Tests and gates

- `tests/**` and `docs/verification/test-oracle.json` are the **frozen test oracle**. Never edit, weaken, skip or
  delete a frozen test to get green. New live checks go in `tools/Boo.VerifyLive` (it links the existing harness).
- `windows-ci` and `demo-ci` must be green on the PR head. `scripts/ci/assert-tests-ran.ps1` rejects empty or skipped
  runs; do not bypass it.
- The real-key round trip is the manual `live-ai-smoke` workflow (`-f journeys=true` for every live journey).
- Never add or edit rows in the PR table of `HANDOFF.md`, the table of `docs/DECISIONS.md` or the tables of
  `docs/FEATURE_MAP.md` (frozen history). Write your own fragment file instead: `docs/handoff/<pr>.md`,
  `docs/decisions/<pr>-<slug>.md`, `docs/feature-map/<named-id>.md` (BOO-DOCS-001, `docs/quality/RULES.md`).

## Branches, keys and safety

- Work on a branch and open a PR. Never push to `main` or `lane/face`, never merge, tag or release unless the owner
  explicitly says so for that change.
- Keys live only in repository secrets (`BOO_LIVE_*_KEY`) or Boo's own DPAPI files. Never print, log, commit or
  screenshot a key; logs record lengths only. Do not touch signing secrets.
- Boo is single-instance: quit any running Boo before a native run, and do not use the PC's mouse or keyboard while
  FlaUI drives it.

## Writing for the owner

Plain words, no jargon; short. Anything he must review or approve is a visual page, not a wall of text.
