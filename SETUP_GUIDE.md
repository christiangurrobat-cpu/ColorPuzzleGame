# Quick Setup Guide - Level Selection UI with 10 Levels

## Step-by-Step Unity Editor Setup

### STEP 1: Script Files
All scripts have been updated automatically:
- ✅ `LevelData.cs` - Now supports 10 levels (Levels 5-10 added)
- ✅ `UIManager.cs` - Enhanced with animations and smooth transitions
- ✅ `LevelButtonAnimator.cs` - NEW: Handles wave and hover animations
- ✅ `LevelProgressManager.cs` - No changes needed (already compatible)
- ✅ `ColorPuzzleManager.cs` - No changes needed (already compatible)

### STEP 2: Prepare Your Level Selection Panel in the UI Hierarchy

Navigate to your Canvas → Level Selection Panel and ensure it has a proper layout.

**Recommended Hierarchy Structure:**
```
Canvas
├── MainMenuPanel
├── LevelSelectPanel
│   ├── Title (TMP_Text)
│   ├── LevelButtonsContainer (VerticalLayoutGroup or GridLayoutGroup)
│   │   ├── LevelButton1
│   │   │   └── LockIcon (Image)
│   │   ├── LevelButton2
│   │   │   └── LockIcon (Image)
│   │   ├── LevelButton3
│   │   │   └── LockIcon (Image)
│   │   ├── LevelButton4
│   │   │   └── LockIcon (Image)
│   │   ├── LevelButton5
│   │   │   └── LockIcon (Image)
│   │   ├── LevelButton6
│   │   │   └── LockIcon (Image)
│   │   ├── LevelButton7
│   │   │   └── LockIcon (Image)
│   │   ├── LevelButton8
│   │   │   └── LockIcon (Image)
│   │   ├── LevelButton9
│   │   │   └── LockIcon (Image)
│   │   ├── LevelButton10
│   │   │   └── LockIcon (Image)
│   │   ├── ResetProgressButton
│   │   └── BackButton
└── GamePanel
```

### STEP 3: Create 10 Level Buttons (if you don't already have them)

**For each level button:**
1. Right-click on `LevelButtonsContainer` → UI → Button - TextMeshPro
2. Rename it to `LevelButton1`, `LevelButton2`, etc.
3. Set appropriate text label (e.g., "LEVEL 1")
4. Customize appearance:
   - Border/outline (optional)
   - Font size appropriate for your UI

**Create Lock Icon for each button:**
1. With a level button selected, right-click → UI → Image
2. Rename to `LockIcon`
3. Assign a lock icon sprite or use Unicode character "🔒"
4. Position in the corner of the button
5. Make smaller than the button itself

### STEP 4: Configure UIManager Inspector

1. Select the **UIManager** GameObject in the hierarchy
2. In the Inspector, find the UIManager component
3. Populate these fields:

**Main Panels Reference:**
- Drag `MainMenuPanel` → Main Menu Panel field
- Drag `LevelSelectPanel` → Level Select Panel field  
- Drag `GamePanel` → Game Panel field

**Managers:**
- Drag your `ColorPuzzleManager` GameObject → Puzzle Manager field

**Level Selection Arrays:**
(IMPORTANT: Must be in order Level 1 through Level 10)

- **Level Buttons** (size: 10):
  - Element 0 → LevelButton1
  - Element 1 → LevelButton2
  - Element 2 → LevelButton3
  - Element 3 → LevelButton4
  - Element 4 → LevelButton5
  - Element 5 → LevelButton6
  - Element 6 → LevelButton7
  - Element 7 → LevelButton8
  - Element 8 → LevelButton9
  - Element 9 → LevelButton10

- **Lock Icons** (size: 10):
  - Element 0 → LockIcon from LevelButton1
  - Element 1 → LockIcon from LevelButton2
  - (Continue for all 10...)
  - Element 9 → LockIcon from LevelButton10

**Animation Settings (Optional):**
- Panel Transition Duration: 0.3 (default is fine)

### STEP 5: Button Colors Configuration

In the UIManager Inspector, you'll see:
- **Unlocked Level Color**: Purple (0.4745, 0.3333, 0.9098, 1)
- **Locked Level Color**: Dark Gray (0.2039, 0.2196, 0.3137, 1)

These are already set correctly. You can adjust if you want different colors:
- Select the color field to customize

### STEP 6: Configure LevelButtonAnimator Settings (Optional)

Each level button will automatically get the `LevelButtonAnimator` component added by code.

To customize animation settings, select any **LevelButton** in inspector and find **LevelButtonAnimator** section:

**Wave Animation:**
- Floating Speed: 2 (higher = faster wave)
- Floating Height: 15 (higher = larger up/down motion)
- Wave Delay: 0.1 (delay between each button's animation)

**Hover Animation:**
- Hover Scale: 1.15 (1.0 = no scale, 1.15 = 15% bigger)
- Hover Animation Duration: 0.2 (seconds)

**Unlock Animation:**
- Unlock Scale Pulse: 1.2 (max scale when unlocked)
- Unlock Animation Duration: 0.6 (seconds)

**Recommendations:**
- Keep defaults for balanced look
- Increase Wave Delay to 0.15-0.2 for slower cascade
- Increase Floating Speed to 3 for faster wave

### STEP 7: Test Everything

1. **Play the game** in the Editor
2. **Check Main Menu** loads first
3. **Click "Play/Start Game"** button to show Level Selection
4. **Verify**:
   ✅ 10 buttons appear (labeled Level 1-10)
   ✅ Level 1 is purple (unlocked)
   ✅ Levels 2-10 are dark gray (locked)
   ✅ Lock icons appear on Levels 2-10
   ✅ Buttons smoothly float up and down (wave animation)
   ✅ Hover over buttons = they grow slightly
   ✅ Clicking Level 1 loads the game
   ✅ Clicking locked level = nothing happens (stays in menu)
   ✅ Click Back button = returns to menu with fade
   ✅ Menu transitions smoothly between panels
5. **Play Level 1** and complete it
6. **Return to Level Selection**:
   ✅ Level 2 is now purple (unlocked)
   ✅ Level 2 has a pulse animation (unlock animation)
   ✅ Lock icon removed from Level 2
   ✅ Can click Level 2 to play

### STEP 8: Common Issues & Solutions

**Problem**: Lock icons not showing/hiding
- **Solution**: Check that lock icons are assigned to the correct array indices

**Problem**: 10 buttons not appearing
- **Solution**: Ensure levelButtons array in UIManager has size 10 and all slots filled

**Problem**: Wave animation not smooth
- **Solution**: Check floating speed isn't too high (default 2 is good)

**Problem**: Buttons don't become interactable after level completion
- **Solution**: Ensure level completion logic in ColorPuzzleManager calls through properly (should be automatic)

**Problem**: Panels don't fade between scenes
- **Solution**: All panels need CanvasGroup components (will be added automatically by UIManager)

### STEP 9: Next Steps

✅ **Done!** Your Level Selection UI is now ready!

**Optional Enhancements:**
- Add a scroll view if you plan more than 10 levels
- Add sound effects to button clicks/hovers
- Add particle effects to unlock animation
- Add background music to level selection menu
- Add level difficulty stars

---

**Need Help?**
- Check LEVEL_SELECTION_IMPROVEMENTS.md for technical details
- All scripts are fully commented
- Test one feature at a time to isolate issues

Enjoy your enhanced Level Selection UI! 🎮✨
