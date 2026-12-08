# Level Selection UI Architecture

## System Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                         Unity Canvas                             │
├─────────────────────────────────────────────────────────────────┤
│                                                                   │
│  ┌──────────────────┐  ┌──────────────────┐  ┌──────────────────┐
│  │  Main Menu Panel │  │Level Select Panel│  │   Game Panel     │
│  │                  │  │                  │  │                  │
│  │ [Play]           │  │ [Level 1] 🔓     │  │   Grid 6x6       │
│  │ [Options]        │  │ [Level 2] 🔒     │  │   Color Buttons  │
│  │ [Exit]           │  │ [Level 3] 🔒     │  │   Result Text    │
│  │                  │  │ [Level 4] 🔒     │  │   [Back]         │
│  │                  │  │ [Level 5] 🔒     │  │   [Restart]      │
│  │                  │  │ [Level 6] 🔒     │  │   [Next Level]   │
│  │                  │  │ [Level 7] 🔒     │  │                  │
│  │                  │  │ [Level 8] 🔒     │  │                  │
│  │                  │  │ [Level 9] 🔒     │  │                  │
│  │                  │  │ [Level 10]🔒     │  │                  │
│  │                  │  │ [Reset][Back]    │  │                  │
│  └──────────────────┘  └──────────────────┘  └──────────────────┘
│        ↑                      ↑                       ↑            │
│        └──────────────────────┴───────────────────────┘            │
│                  Smooth Fade Transitions (0.3s)                   │
└─────────────────────────────────────────────────────────────────┘
```

## Data Flow Diagram

```
┌──────────────────────────────────────────────────────────────┐
│                    Game Start                                 │
└────────────────────────┬─────────────────────────────────────┘
						 │
						 ▼
				  ┌──────────────┐
				  │ UIManager    │
				  │ Start()      │
				  └──────┬───────┘
						 │
						 ├─→ SetupLevelButtonsOnce()
						 │       • Adds LevelButtonAnimator to each button
						 │       • Adds EventTrigger for hover detection
						 │       • Sets up onClick listeners
						 │
						 └─→ ShowMainMenu()
							 • Activates mainMenuPanel
							 • Deactivates others
									│
									▼
						 [User Clicks Play]
									│
									▼
						 ShowLevelSelection()
						 └────────────────────────┐
												  ▼
						  ┌─────────────────────────────────────┐
						  │  LevelProgressManager               │
						  │  IsLevelUnlocked(levelNumber)       │
						  └──────────────┬──────────────────────┘
										 │
					┌────────────────────┘
					│
					▼
		RefreshLevelSelectButtons()
		├─→ Check each level: Unlocked or Locked?
		├─→ Update button colors:
		│   ├─ Unlocked: Purple (0.4745, 0.3333, 0.9098)
		│   └─ Locked: Dark Gray (0.2039, 0.2196, 0.3137)
		├─→ Set button.interactable
		├─→ Show/Hide lock icons
		└─→ Play unlock animations if level just unlocked
					│
					▼
		LevelButtonAnimator (per button)
		├─→ ApplyFloatingAnimation() every frame
		│   └─ Sine wave motion: (Sine(time * speed) * height)
		├─→ OnPointerEnter(): Scale up to 1.15x
		├─→ OnPointerExit(): Scale back to 1.0x
		└─→ PlayUnlockAnimation(): Pulse 1.0x → 1.2x → 1.0x


						 [User Clicks Level 1]
									│
									▼
				   LevelProgressManager.IsLevelUnlocked(1) ✓
									│
									▼
						StartLevelByIndex(0)
									│
					┌───────────────┼───────────────┐
					▼               ▼               ▼
			ShowGame() ──→ ColorPuzzleManager.LoadLevel(0)
			(Fade in)          └─→ Loads Level 1 puzzle
								   │
								   ▼
							[Player Plays Level]
								   │
								   ▼
							Player Completes Level
								   │
					┌──────────────┘
					▼
		ColorPuzzleManager.CheckWin()
		└─→ true:
			├─→ LevelProgressManager.UnlockNextLevel(1)
			│   └─→ Saves unlocked level to PlayerPrefs
			├─→ Shows "VICTORY! LEVEL 1 COMPLETE!"
			└─→ Shows "Next Level" button
					   │
					   ▼
				[User Clicks Back]
					   │
					   ▼
		UIManager.ShowLevelSelection()
					   │
					   ▼
		RefreshLevelSelectButtons()
					   │
			Now Level 2 is Unlocked! ✓
					   │
		LevelButtonAnimator.PlayUnlockAnimation()
		[Level 2 pulses: 1.0x → 1.2x → 1.0x]
```

## PlayerPrefs Save Data

```
Key: "ColorQuest_UnlockedLevel"
Value: 1-10 (highest level unlocked)

Example Progression:
┌─────────────────────────────────┐
│ Game Start                      │
│ PlayerPrefs["ColorQuest_UnlockedLevel"] = 1
│ Levels 1 unlocked, 2-10 locked  │
└─────────────────────────────────┘
				│
				▼
		Complete Level 1
				│
				▼
┌─────────────────────────────────┐
│ PlayerPrefs["ColorQuest_UnlockedLevel"] = 2
│ Levels 1-2 unlocked, 3-10 locked │
└─────────────────────────────────┘
				│
				▼
		[... repeat for levels 3-9 ...]
				│
				▼
		Complete Level 9
				│
				▼
┌──────────────────────────────────┐
│ PlayerPrefs["ColorQuest_UnlockedLevel"] = 10
│ All levels 1-10 unlocked!        │
│ Next level button hidden         │
│ Message: "ALL LEVELS COMPLETED!" │
└──────────────────────────────────┘
				│
				▼
		Reset Progress Button
				│
				▼
┌─────────────────────────────────┐
│ PlayerPrefs["ColorQuest_UnlockedLevel"] = 1
│ Back to Level 1 unlocked only    │
└─────────────────────────────────┘
```

## Animation Timeline Example

```
Wave Animation (Continuous Loop):
┌─────────────────────────────────────────────────────────────┐
│ Level 1: ╔════╗     ╔════╗     ╔════╗
│          ║    ║     ║    ║     ║    ║ (offset: 0s)
│
│ Level 2:    ╔════╗     ╔════╗
│            ║    ║     ║    ║ (offset: 0.1s)
│
│ Level 3:       ╔════╗     ╔════╗
│               ║    ║     ║    ║ (offset: 0.2s)
│
│ Level 4:          ╔════╗     ╔════╗
│                  ║    ║     ║    ║ (offset: 0.3s)
│
│ Level 5:             ╔════╗     ╔════╗
│                     ║    ║     ║    ║ (offset: 0.4s)
│
└─────────────────────────────────────────────────────────────┘
		   ↑ Creates smooth cascading wave effect ↑
```

Hover Animation:
```
Timeline: 0s          0.1s         0.2s (duration)
		  │            │            │
Power:    1.0x ─→ 1.075x (smooth) → 1.15x
		  │            │            │
		  └─────────────┴────────────┘
		  SmoothStep Easing Function
		  (smooth acceleration + deceleration)
```

Unlock Animation:
```
Timeline: 0s          0.3s         0.6s
		  │            │            │
Scale:    1.0x ─→ smooth ─→ 1.2x ─→ smooth ─→ 1.0x
		  │            │            │
		  └─────────────┴────────────┘
			Unlock Pulse
		  (satisfying pop effect)
```

Panel Transitions:
```
Timeline: 0s          0.15s        0.3s
		  │            │            │
Alpha:    Old:1.0 ─→   0.5    ─→   0.0
		  New:0.0 ─→   0.5    ─→   1.0
		  │            │            │
		  └─────────────┴────────────┘
		  Simultaneous Fade Out/In
		  (professional smooth transition)
```

## Component Architecture

```
LevelButtonAnimator
├── Update() Loop
│   └── ApplyFloatingAnimation()
│       ├── Calculate sine wave offset
│       └── Update RectTransform.anchoredPosition
│
├── OnPointerEnter() [via EventTrigger]
│   └── StartCoroutine(ScaleToHover())
│       ├── Lerp from current scale to 1.15x
│       └── Use SmoothStep easing
│
├── OnPointerExit() [via EventTrigger]
│   └── StartCoroutine(ScaleToNormal())
│       ├── Lerp from current scale to 1.0x
│       └── Use SmoothStep easing
│
└── PlayUnlockAnimation() [Public method]
	└── StartCoroutine(UnlockPulseAnimation())
		├── Phase 1: Scale 1.0x → 1.2x
		├── Phase 2: Scale 1.2x → 1.0x
		└── Use SmoothStep easing
```

UIManager
```
UIManager
├── Setup
│   ├── SetupLevelButtonsOnce()
│   │   ├── Add LevelButtonAnimator to each button
│   │   ├── Add EventTrigger component
│   │   └── Setup onClick listeners
│   │
│   └── levelButtons[10] = [Level 1 Button ... Level 10 Button]
│       lockIcons[10] = [Lock Icon 1 ... Lock Icon 10]
│
├── Panel Management
│   ├── ShowMainMenu()
│   ├── ShowLevelSelection()
│   ├── ShowGame()
│   └── TransitionPanels() ─→ Fade animation
│
├── Level Selection
│   ├── RefreshLevelSelectButtons()
│   │   ├── Check each level's unlock status
│   │   ├── Update colors
│   │   ├── Show/hide lock icons
│   │   └── Play unlock animation if needed
│   │
│   └── StartLevelByIndex(levelIndex)
│       ├── Check IsLevelUnlocked()
│       ├── ShowGame()
│       └── ColorPuzzleManager.LoadLevel()
│
└── Reset
	└── ResetLevelProgress()
		├── LevelProgressManager.ResetProgress()
		└── RefreshLevelSelectButtons()
```

---

This architecture ensures:
✅ Clean separation of concerns
✅ Smooth animations on all interactions
✅ Proper level progression and data persistence
✅ Responsive UI that works on all screen sizes
✅ Performance optimized with coroutines

