Section: Notch and presence
Replaces: N2

| # | Feature | How verified | Proof |
| --- | --- | --- | --- |
| hanging-panel | **The hanging panel** opens from Ctrl+Alt+B, the tray or a click on the eyes. Home and Chat use a 420 × 330 sheet. Sources scroll below the answer. During review the sheet grows up to 520 DIP tall, with Approve and Cancel outside the scrolling details. Settings (640 × 520) supports repeated sidebar navigation. Docking stays inside the selected work area. Ctrl+1/2/3 and F6 change views. Esc and Close hide the sheet. "Open in a window" opens a movable, resizable 760 × 520 window. | UNVERIFIED | Offscreen layout checks (mock) in `tools/Boo.PanelProbe/Program.cs`. Open, close and reopen in `tests/Boo.Ui.Tests/BooSmokeTests.cs::OpenShortcut_CtrlAltB_OpensCompanionWindow`. Pending live evidence from `tools/Boo.VerifyLive/LiveJourneyTests.cs::J0_NotchWakes_OnHotkey`, `tools/Boo.VerifyLive/LiveJourneyTests.cs::J4_Research_ShowsRealSourceLinks` and `tools/Boo.VerifyLive/LiveJourneyTests.cs::J5_ApplyThenUndo_OnlyAfterApproval`. |
