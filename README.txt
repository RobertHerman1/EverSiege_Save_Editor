EverSiege Save Editor - Age 20 Customizer
=========================================

This tool allows you to customize Age 20 (the final age) in your EverSiege campaign save file.

FEATURES:
- Select Boss (Evil Faction): Dreadwing, Kadath, or Leskard
- Select 2 Creature Lairs (Enemy Factions): Gluttors, Fateweavers, Dark Elves, or Vinewraith
- Select Elements for each foe: Bleed, Poison, Frost, Fire, Acid, Thunder
- Select 6 Boons (Strategic Points): Various buildings and quest givers
- Select 19 Distortions (Ascensions): Various difficulty modifiers
- Edit Map and Game Seeds

USAGE:
1. Run EverSiegeSaveEditor.exe
2. When prompted, enter the path to your Campaign.sav file
   (You can drag and drop the file into the console window)
3. Use the menu to configure your Age 20 settings
4. Generate the modified save file
5. Copy the generated save to your game's save folder

SAVE FILE LOCATION:
Your EverSiege save files are typically located at:
%LOCALAPPDATA%\KingdomLegacy\Saved\SaveGames\

IMPORTANT NOTES:
- Always backup your original save file before modifying!
- The tool creates new files in the "Outputted Save Files" folder
- Seed modifications are fully supported
- Boss/Lair/Element changes require path length matching (may not always work)
- Boon and Distortion array changes are complex and may require manual editing

CURRENT LIMITATIONS:
- Only modifies Age 20
- Cannot add missing evolutions/unlocks (complex array modification)
- Path-based changes may fail if old/new paths have different lengths

BUILD REQUIREMENTS (if building from source):
- .NET 8.0 SDK
- Run: dotnet build

VERSION: 1.0
