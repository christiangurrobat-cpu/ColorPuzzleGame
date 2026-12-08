# 🎨 Visual Guide - Level Selection UI Improvements

## Wave Animation Visual

```
Time progression (left to right, top to bottom):

┌─ Frame 1 ──────────────────────────────────────────────────────────┐
│                                                                      │
│  Level 1  ▮▯▯▯▯  (wave height: bottom)                             │
│  Level 2     ▮▯▯▯  (wave height: slightly up)                      │
│  Level 3        ▮▯▯▯  (wave height: middle up)                     │
│  Level 4           ▮▯▯▯  (wave height: towards top)                │
│  Level 5              ▮▯▯▯  (wave height: at top)                  │
│  Level 6                 ▮▯▯▯  (wave height: towards down)         │
│  Level 7                    ▮▯▯▯  (wave height: middle down)       │
│  Level 8                       ▮▯▯▯  (wave height: slightly down)  │
│  Level 9                          ▮▯▯▯  (wave height: bottom)      │
│  Level 10                            ▮▯▯▯  (wave height: slightly up)
│                                                                      │
└──────────────────────────────────────────────────────────────────────┘

┌─ Frame 2 (0.1s later) ──────────────────────────────────────────────┐
│                                                                      │
│     Level 1  ▮▯▯▯▯  (has moved up in wave)                         │
│     Level 2     ▮▯▯▯  (has moved up in wave)                       │
│     Level 3        ▮▯▯▯  (has moved up in wave)                    │
│     Level 4           ▮▯▯▯  (has moved up in wave)                 │
│     Level 5              ▮▯▯▯  (has moved down in wave)            │
│     Level 6                 ▮▯▯▯  (has moved down in wave)         │
│     Level 7                    ▮▯▯▯  (has moved down in wave)      │
│     Level 8                       ▮▯▯▯  (has moved down in wave)   │
│     Level 9                          ▮▯▯▯  (still bottom)          │
│     Level 10                            ▮▯▯▯  (is rising)          │
│                                                                      │
└──────────────────────────────────────────────────────────────────────┘

Animation continues in a loop, creating a smooth cascade effect ↓
All motion is smooth (sine wave), no sudden jerky movements
```

## Button States Visual

```
┌─────────────────────────────────────────────────────────────┐
│                   LEVEL SELECTION SCREEN                    │
├─────────────────────────────────────────────────────────────┤
│                                                              │
│  ╭─────────────────────────────────────┬──────────────────╮ │
│  │ LEVEL 1          ✓                  │ (Unlocked)       │ │
│  │ Purple / Bright Color               │ Interactable     │ │
│  │ No Lock Icon                        │ Hover: 1.15x    │ │
│  ╰─────────────────────────────────────┴──────────────────╯ │
│                                                              │
│  ╭─────────────────────────────────────┬──────────────────╮ │
│  │ LEVEL 2          🔒                 │ (Locked)         │ │
│  │ Dark Gray Color                     │ Not Interactable │ │
│  │ Lock Icon Visible                   │ No Hover Effect  │ │
│  ╰─────────────────────────────────────┴──────────────────╯ │
│                                                              │
│  ╭─────────────────────────────────────┬──────────────────╮ │
│  │ LEVEL 3          🔒                 │ (Locked)         │ │
│  │ Dark Gray Color                     │ (Same as 2)      │ │
│  │ Lock Icon Visible                   │                  │ │
│  ╰─────────────────────────────────────┴──────────────────╯ │
│                                                              │
│         [Continue for Levels 4-10...]                       │
│                                                              │
│         [Reset Progress]  [Back to Menu]                    │
│                                                              │
└─────────────────────────────────────────────────────────────┘

Colors:
  Unlocked: #78558F (Purple, 0.4745, 0.3333, 0.9098)
  Locked:   #353D50 (Dark Gray, 0.2039, 0.2196, 0.3137)
```

## Hover Effect Visualization

```
Normal State          Hover State          Post-Hover State
─────────────────     ──────────────────   ─────────────────

┌──────────────┐      ┌────────────────┐   ┌──────────────┐
│              │      │                │   │              │
│  LEVEL 5     │  →   │    LEVEL 5     │→  │  LEVEL 5     │
│ 🔓 (Scale:1.0x)     │   🔓 (Scale:1.15x) │ 🔓 (Scale:1.0x)
│              │      │                │   │              │
└──────────────┘      └────────────────┘   └──────────────┘

 Animation:
 Duration: 200ms (SmoothStep easing)

 Timeline:
 0ms    ─→  100ms   ─→  200ms
 1.0x   ─→  1.075x  ─→  1.15x  (on hover)

 Then reverse on mouse exit:
 200ms  ←─  100ms   ←─  0ms
 1.15x  ←─  1.075x  ←─  1.0x   (on exit)
```

## Unlock Animation Sequence

```
When Level 2 becomes unlocked (player completes Level 1):

Stage 1: Rest State (1.0x scale)
┌──────────────────┐
│                  │
│   LEVEL 2 🔓     │  ← Scale: 1.0x (same as all others)
│                  │
└──────────────────┘

Stage 2: Scale Up (0-300ms of animation)
┌────────────────────────┐
│                        │
│     LEVEL 2 🔓         │  ← Scale: grows to 1.2x
│                        │
└────────────────────────┘
(SmoothStep easing from 1.0x to 1.2x)

Stage 3: Scale Peak (300ms of animation)
┌────────────────────────┐
│                        │
│     LEVEL 2 🔓         │  ← Scale: 1.2x (peak)
│                        │
└────────────────────────┘

Stage 4: Scale Down (300-600ms of animation)
┌──────────────────┐
│                  │
│   LEVEL 2 🔓     │  ← Scale: shrinks back to 1.0x
│                  │
└──────────────────┘
(SmoothStep easing from 1.2x to 1.0x)

Total Duration: 600ms (very satisfying!)
Uses easing: Makes motion smooth, not linear/robotic
```

## Panel Transition Animation

```
Timeline of Main Menu → Level Selection Transition:

T=0ms (Start)           T=150ms (Mid)           T=300ms (Complete)
──────────────────      ──────────────────      ──────────────────

Menu: Alpha 1.0         Menu: Alpha 0.5         Menu: Alpha 0.0
Level: Alpha 0.0        Level: Alpha 0.5        Level: Alpha 1.0

┌──────────────┐        ┌──────────────┐        ┌──────────────┐
│              │        │              │        │              │
│ PLAY BUTTON  │        │ (Fading...)  │        │ LEVEL 1 🔓   │
│              │        │              │        │      2 🔒    │
│[Options] [Exit]│      │[Levels fade│ │        │ ... etc     │
│              │        │in...]       │        │              │
└──────────────┘        └──────────────┘        └──────────────┘

Easing: Linear fade (smooth and constant)
CanvasGroup Alpha Values:
  Old Panel: 1.0f → 0.0f
  New Panel: 0.0f → 1.0f
(Both happen simultaneously for smooth crossfade)
```

## Initial Load State

```
Game Start - First Time Ever:

┌──────────────────────────────────────────┐
│         COLOR PUZZLE GAME                │
│                                          │
│    ╔═════════════════════════════════╗   │
│    ║  LEVEL 1          ✓ UNLOCKED    ║   │
│    ║  Purple / Clickable              ║   │
│    ╚═════════════════════════════════╝   │
│                                          │
│    ╔═════════════════════════════════╗   │
│    ║  LEVEL 2          🔒 LOCKED      ║   │
│    ║  Dark Gray / Unclickable         ║   │
│    ╚═════════════════════════════════╝   │
│                                          │
│    ╔═════════════════════════════════╗   │
│    ║  LEVEL 3          🔒 LOCKED      ║   │
│    ║  Dark Gray / Unclickable         ║   │
│    ╚═════════════════════════════════╝   │
│                                          │
│         [Only Level 1 is playable]       │
│                                          │
│    [Reset Progress]   [Back]             │
│                                          │
└──────────────────────────────────────────┘

PlayerPrefs Status:
  "ColorQuest_UnlockedLevel" = 1
```

## After Completing Level 1

```
Player completes Level 1, returns to Level Selection:

┌──────────────────────────────────────────┐
│         COLOR PUZZLE GAME                │
│                                          │
│    ╔═════════════════════════════════╗   │
│    ║  LEVEL 1          ✓ UNLOCKED    ║   │
│    ║  Purple / Clickable              ║   │
│    ╚═════════════════════════════════╝   │
│                                          │
│    ╔═════════════════════════════════╗   │
│    ║  LEVEL 2          ✓ UNLOCKED    ║   │  ← JUST UNLOCKED!
│    ║  Purple / Clickable              ║   │    (Pulse animation
│    ║  [No lock icon]                  ║   │     just finished)
│    ╚═════════════════════════════════╝   │
│                                          │
│    ╔═════════════════════════════════╗   │
│    ║  LEVEL 3          🔒 LOCKED      ║   │
│    ║  Dark Gray / Unclickable         ║   │
│    ╚═════════════════════════════════╝   │
│                                          │
│         [Can now play Level 2!]          │
│                                          │
│    [Reset Progress]   [Back]             │
│                                          │
└──────────────────────────────────────────┘

PlayerPrefs Status:
  "ColorQuest_UnlockedLevel" = 2

Visual Changes:
  ✓ Level 2 button turned purple
  ✓ Level 2 lock icon disappeared
  ✓ Level 2 pulse animation played (1.0x → 1.2x → 1.0x)
  ✓ Level 2 is now clickable/interactable
```

## Wave Animation Layout

```
Arrangement of 10 Level Buttons (Vertical Stack):

		 Level Selection Container
		 ┌──────────────────────┐
		 │   Title: "LEVELS"    │
		 │                      │
		 │ ┌──────────────────┐ │
	┌─→  │ │  Level 1  🌊     │ │  ← Wave Offset: 0s
	│    │ └──────────────────┘ │
	│    │                      │
	│    │ ┌──────────────────┐ │
	│─→ │ │  Level 2  🌊     │ │  ← Wave Offset: 0.1s
	│    │ └──────────────────┘ │
	│    │                      │
	│    │ ┌──────────────────┐ │
	│─→ │ │  Level 3  🌊     │ │  ← Wave Offset: 0.2s
	│    │ └──────────────────┘ │
	│    │                      │
	│    │ ┌──────────────────┐ │
	│─→ │ │  Level 4  🌊     │ │  ← Wave Offset: 0.3s
	│    │ └──────────────────┘ │
	│    │                      │
	│    │ ┌──────────────────┐ │
	│─→ │ │  Level 5  🌊     │ │  ← Wave Offset: 0.4s
	│    │ └──────────────────┘ │
	│    │                      │
	│    │ [... Levels 6-10]     │
	│    │                      │
	│    │ ┌──────────────────┐ │
	└─→ │ │ [Reset] [Back]   │ │
		 │ └──────────────────┘ │
		 └──────────────────────┘

Each button independently plays the same wave animation,
but starts at a different time (offset by waveDelay).
Result: Cascading wave effect like dominoes falling.
```

## Color Palette Reference

```
Dark Blue Background (Canvas):
  RGB: (51, 51, 102)  or #333366
  Used for: Canvas background

Unlocked Button Color (Purple):
  RGB: (121, 85, 232) or #7955E8
  Hex Normalized: (0.4745, 0.3333, 0.9098)
  Used for: Playable level buttons

Locked Button Color (Dark Gray):
  RGB: (52, 56, 80)   or #343850
  Hex Normalized: (0.2039, 0.2196, 0.3137)
  Used for: Unplayable level buttons

Lock Icon Color (White):
  Used on locked buttons for visibility
  Emoji: 🔒 or custom lock sprite

Text Color:
  Use white text for contrast on purple buttons
  Use light gray text for locked buttons
```

---

This visual guide should help you understand exactly what the animations and UI will look like! 🎨✨

