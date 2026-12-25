# Boo Kanban

**25 Dec 2026 · Sprint 1 open · PC acceptance pending**

[10-minute Batch 1 check](verification/batch1-pc-script.md) · [Pipeline](PIPELINE_PRINCIPLES.md) · [Handoffs](handoff/)

This board is the repo's single source of truth for Vikas's Bluey Chief of Staff dashboard. Read it first.
On each change of state, update only your lane and its PR handoff. Record the date, PR, full head SHA, evidence
link, blocker and next action. For a read-only lane, give that update to the board keeper. The board keeper
mirrors the same fields to the dashboard and checks both copies before marking them synced. If they differ,
verify the PR and run first. Dashboard reconciliation for this snapshot is pending.

## Product goal and frozen design

Boo stays out of the way until you need it. In Sprint 1, install Boo, save an OpenAI key, wake the eyes, type
or speak a question, see the pointer land on the right thing and stop Boo immediately.

- **Living Ink, face D** · The frozen brief is `%USERPROFILE%\bluey-design-assets\living-ink\LIVING_INK_SPEC.md`
  (external, [recorded here](verification/2026-11-12-living-ink-evidence.md)). See the
  [checked-in geometry](design/boo-notch-spec.json) and [gallery](verification/living-ink/gallery-contact-sheet.png).
- **Frozen oracle rev 49** · [#189 panel baseline](https://github.com/vikas53953/bluey/blob/6ee6d4b0a8a86554abb7d5d96deee1da7b72b949/docs/verification/test-oracle.json).
  The [integration snapshot](https://github.com/vikas53953/bluey/blob/18fa787b977dd242d1ce8e54d53ae7fb2e20897d/docs/verification/test-oracle.json)
  is rev 48. [#190](https://github.com/vikas53953/bluey/blob/2c7706ebd94dce2da13230cabe91d8fad198a0a1/docs/verification/test-oracle.json)
  carries rev 52. Verify the manifest at the SHA being tested. Never replace it to match this board.

## Active GPT-6.3 Astra lanes

| Lane | Working on | Next handoff |
| --- | --- | --- |
| 1 · Independent verification | [#189 hanging panel](https://github.com/vikas53953/bluey/pull/189) · `6ee6d4b0a8a86554abb7d5d96deee1da7b72b949` | Report exact-head evidence and any reproducible failures. |
| 2 · Independent verification | [#190 notch words](https://github.com/vikas53953/bluey/pull/190) · `2c7706ebd94dce2da13230cabe91d8fad198a0a1` | Check the delta over #189 and recheck after retargeting. |
| 3 · Documentation | [#191](https://github.com/vikas53953/bluey/pull/191) · Astra pipeline, this board and the [PC script](verification/batch1-pc-script.md) | [Handoff](handoff/191.md) · See PR for the current SHA and checks. Independent review and owner test pending. |
| 4 · Triage | Open PRs and Sprint 1 dependencies | Return the disposition of each PR and a proposal for parallel Sprint 2 work. |

## Blocked / needs Vikas

- [ ] Rotate `BOO_LIVE_OPENAI_KEY` in GitHub secrets and confirm with a real run. Share only the run link.
- [ ] Decide merges after the gates pass. [#188](https://github.com/vikas53953/bluey/pull/188) holds the
  [sprint backlog](https://github.com/vikas53953/bluey/blob/37df877e403c9f9375795c9c1ebbcb879e647c8c/docs/BACKLOG.md).
  #190 currently targets #189's branch. Land #189 first, then retarget #190 to `lane/face` and reverify the new head.
- [ ] Run the [10-minute PC check](verification/batch1-pc-script.md) on the private build containing both UI changes.
  Record the build SHA and results. Use this version for that build in place of #188's older window instructions.

## Queued / next

1. Close Sprint 1 only after all gates below pass. Reproduce each failure, fix it and repeat the affected checks.
2. After closure, confirm Sprint 2 research scope (R1–R3), architecture and [feature map](FEATURE_MAP.md)
   with Vikas. Split independent work by file ownership, for example research answers and source display,
   with fresh verification lanes. No Sprint 2 implementation while Sprint 1 is open.

## Verified / done

**Manual · Git history** · [`lane/face` at 18fa787](https://github.com/vikas53953/bluey/commit/18fa787b977dd242d1ce8e54d53ae7fb2e20897d)
includes [#185 Stop acknowledgement](https://github.com/vikas53953/bluey/pull/185) and
[#186 silent voice recovery](https://github.com/vikas53953/bluey/pull/186). This establishes what merged.
The combined UI and Vikas's PC result remain **UNVERIFIED**.

## Definition of done and real-app verification gate

- [ ] Current head is up to date, the deterministic check and required CI pass, and independent Astra review,
  QA and the [merge gates](PIPELINE_PRINCIPLES.md#how-merges-happen) cover that SHA.
- [ ] Each sprint feature has a linked GitHub-hosted Windows run of published `Boo.exe` driven by FlaUI.
  Use real OpenAI for AI paths, including `live-ai-smoke` journeys and `native-voice-e2e` for voice.
  Inspect screenshots and logs, including matched before/after UI behavior. Mock gates alone cannot close a card.
- [ ] Vikas records **BATCH 1 OK** on the same tested build. Missing proof stays **UNVERIFIED**.
  A run that cannot start stays **BLOCKED** with the reason and owner.
