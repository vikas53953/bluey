# Batch 1 · Vikas's 10-minute PC check

**DRAFT · manual · UNVERIFIED** · 25 Dec 2026 · [Sprint 1 board](../KANBAN.md)

Use the private Windows build with **both** [the hanging panel](https://github.com/vikas53953/bluey/pull/189)
and [notch words](https://github.com/vikas53953/bluey/pull/190). Check the build SHA on the handoff first.
If either change is missing, report **wrong build** and stop. This updates
[#188's 13 checks](https://github.com/vikas53953/bluey/blob/37df877e403c9f9375795c9c1ebbcb879e647c8c/docs/verification/batch1-test-script.md)
for that combined build. The ten minutes start after download.

Have a mic, speakers and your OpenAI key ready. Quit any older Boo from the tray. Turn on Windows **Animation
effects**. Use a clean display with a harmless, scrollable page containing a search box. Boo can send the selected
screen and your speech to OpenAI. Keep private windows closed. Never share the key or photograph Settings.

Tick each result as you go. If a check fails, note the step and what happened. Mark any step you cannot try **blocked**.

## 0–3 minutes · Open and set up

| Step | Try this | What to look for | Result |
| --- | --- | --- | --- |
| 1 | Unzip **boo-installer-win-x64** from the agreed run and run `Boo-win-Setup.exe`. | Boo starts in the background. Find **Boo companion** in the tray. | ☐ Pass ☐ Fail |
| 2 | Press **Ctrl+Alt+B**. Choose **Ask Boo**, then the **Settings** gear. | A dark panel (about 420 × 330) hangs just below the eyes. **Home** has a greeting, focus card, **History** and **Ask Boo**. **Chat** has an **Ask Boo…** box, Send arrow, **Talk** and **Open in a window**. **Settings** expands to about 640 × 520 with a sidebar. | ☐ Pass ☐ Fail |
| 3 | Under **General** select the display and leave **Reduced motion** off. Under **Voice** pick the mic. In **AI and keys** choose OpenAI, enter your key in Boo only and press **Save settings**. | Settings saved and the key box clears. Press **Ctrl+2** for Chat. Check **Screen sharing off** and the selected display. | ☐ Pass ☐ Fail |
| 4 | Close with **×**. Rest the pointer at the top centre for about a third of a second. Move down through the panel and out. | The eyes wake and the panel opens. It folds when you leave both areas. At rest there is no word beside the eyes. | ☐ Pass ☐ Fail |

## 3–6 minutes · Read the notch, type and talk

| Step | Try this | What to look for | Result |
| --- | --- | --- | --- |
| 5 | Press **Ctrl+Alt+B**, then **Ctrl+2**. Ask `What is the capital of France? Explain in two sentences.` Press **Ctrl+Enter**. Watch the eyes as you send. | **Thinking…** appears to the right of the eyes while Boo thinks, even with Chat open. It clears when Boo answers. Your bubble is on the right and Boo's on the left says **Paris**. | ☐ Pass ☐ Fail |
| 6 | Hold **Ctrl+Alt+Space**, say “What is two plus three?” and release. | The notch says **Listening** during recording. Chat says **Listening… release to send.** The word clears on release. Hear one answer saying **five** and check the text agrees. | ☐ Pass ☐ Fail |
| 7 | Tap **Ctrl+Alt+Space** and release immediately, clearly under 0.2 seconds. | **Hold to talk** appears. Nothing is sent and there is no reply. | ☐ Pass ☐ Fail |
| 8 | During any voice step, watch for a silent reply with text. No need to force it. | If it happens, Boo says it is reading the answer aloud while fetching audio. When playback **starts**, the status changes to “Boo read the answer aloud.” Hear the answer. Silence with “Spoken reply is unavailable” fails. | ☐ Pass ☐ Fail ☐ Not seen |

**Notch clock** · ☐ Pass ☐ Fail · Press **Ctrl+1** for Home. Enter “Clock check”, set 5 minutes, leave Developer
Mode off and press **Start now**. The clock is on the card. Close with **×** and move away. A steady-width
`mm:ss` countdown should tick beside the eyes. Reopen with **Ctrl+Alt+B** and check that the notch time vanishes.
**Pause** and close again. No time should show. Reopen, **Resume**, close and check that the time returns.
Reopen and press **End**. You need only a few ticks.

## 6–10 minutes · Point and stop

| Step | Try this | What to look for | Result |
| --- | --- | --- | --- |
| 9 | Show the test page. In Chat (**Ctrl+2**) send `Explain this page and point at the search box`. Close the panel with **×** and click the browser title bar. | A blue pointer lands on the search box and a peach ring surrounds it. Reopen Boo and check for “Screen explanation is shown.” | ☐ Pass ☐ Fail |
| 10 | Repeat step 9 and scroll the page while the ring is visible. | The pointer and ring disappear immediately. | ☐ Pass ☐ Fail |
| 11 | Use the step 6 shortcut to ask for a short story. While Boo speaks press **Ctrl+Alt+F12**. | Speech stops immediately. The notch shows **Stopped** for about 1.6 seconds. Chat reports **Microphone stopped.** | ☐ Pass ☐ Fail |
| 12 | Ask for another story. While Boo speaks, right-click the eyes. | Speech stops immediately, **Stopped** appears and no menu opens. | ☐ Pass ☐ Fail |
| 13 | Ask for a fresh story for each try. Stop one from the tray menu with **Stop (Ctrl+Alt+F12)** and one with the square Stop button beside **×** on the panel. | Each stops speech immediately and shows **Stopped** on the notch. | Tray ☐ Pass ☐ Fail · Panel ☐ Pass ☐ Fail |

If Boo says **Shortcut busy: use tray**, use the tray to stop and record the blocked shortcut.
For a failure, include the step, expected and actual result, and a safe close-up of Boo only if helpful.

```text
Build SHA / run link __________    Windows __________    Scaling ____%
Failed or blocked steps and what happened ___________________________
Notch clock __________    Silent reply recovery (step 8) __________
Overall   BATCH 1 OK / NOT YET
```

Choose **BATCH 1 OK** only when every required check passed. Step 8 alone may be **Not seen**.
Return this result to the board keeper. Sprint closure also requires the [live runs](../KANBAN.md#definition-of-done-and-real-app-verification-gate).
