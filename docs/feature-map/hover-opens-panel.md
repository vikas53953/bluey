Section: Notch and presence

| # | Feature | How verified | Proof |
| --- | --- | --- | --- |
| hover-opens-panel | **Hover opens the panel** (round 3). Resting the pointer on the notch for 350 ms drops the panel without taking the keyboard from the app in front. Leaving both windows folds it away. A deliberate open stays up. | UNVERIFIED | Pending live evidence from `tools/Boo.VerifyLive/LiveJourneyTests.cs::J7_HoverOpensThePanel_AndItFoldsWhenThePointerLeaves`. The notch smoke check `tests/Boo.Ui.Tests/BooSmokeTests.U8.cs::Notch_HoverStrip_RevealsAndRetracts` covers notch retraction. |
