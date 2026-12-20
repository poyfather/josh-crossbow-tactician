# For Josh · Frost Tactician

**Path of Exile 2 · 1.0 · Mercenary · crossbow · levels 25–100**

## Windows quick install

**[Download Josh.exe](https://github.com/poyfather/josh-crossbow-tactician/raw/refs/heads/main/Josh.exe)** and run it on Windows 10/11 with .NET Framework 4.x. No administrator access or game login needed. This is an unsigned community tool. If Windows blocks it or you prefer a browser, use the ZIP instructions below and open Josh.html directly.

1. Choose **Yes** to add the six missing plans and open the optimizer. Choose **No** for the optimizer alone. Existing .build files are never replaced. On repeat launches you can choose No.
2. In game press **P → Build Planner → Josh | Frost Tactician 25**. The plan is an overlay. Allocate points manually, then switch plans as you progress.
3. In the optimizer enter your level, bonus regular points and earned trials. Use **Compare gear** with your own numbers. Progress is saved in this browser if supported. Export JSON under **Install & save** before changing browsers.

The app opens its embedded page at `%LOCALAPPDATA%\JoshFrostTactician\Josh.html` in your default browser. No game automation or telemetry. To uninstall, remove this folder, the downloaded executable and only the Josh plans you added. Clear local page data in the browser if needed.

SHA-256 for the published executable is `4250B41C8E7D81A511B8EA5AD6A35173EE6F6E0C1427CB5DC7EC0E722967A14E`. Check with `Get-FileHash .\Josh.exe` in PowerShell. To rebuild from source run build.cmd in the extracted project with the 64-bit .NET Framework compiler. The self-check uses a temporary folder and verifies all embedded files byte for byte, including repeat installation.

## Install the in-game plans on Windows

1. Choose **Code → Download ZIP** on GitHub, then **Extract All**. Open the extracted folder. To get only the [level 25 plan](https://raw.githubusercontent.com/poyfather/josh-crossbow-tactician/main/Josh-25.build), right-click the link and save as Josh-25.build. Check that Windows didn't add .txt.
2. Press **Win + R**, enter **shell:Personal** and open **My Games → Path of Exile 2 → BuildPlanner**. Create the BuildPlanner folder if missing. Use the Documents folder for the account running the game, including OneDrive if redirected.
3. Copy **Josh-25.build** or all six .build files directly into that folder. Keep existing plans. Do not put the XML or executable in this folder.
4. Open PoE 2 on your Mercenary, open the passive tree (P by default on PC), then choose **Build Planner** at the top left and **Josh | Frost Tactician 25**. If absent, restart the client and verify file extensions and folder. Compare the highlighted path, ammo and supports. You still allocate points and equip skills yourself. Switch plans manually.
5. Start with **Pin Buildup → Suppressing Fire** for your first two Tactician points. Spend the next pair on **Pin Buildup → Right Where We Want Them**. The first pair helps freeze buildup. The second makes projectile damage build Pin.

| Plan | Regular | Trial | Goal |
| --- | ---: | ---: | --- |
| 25 | 24 | 2 | Remorseless, Battle-hardened, Specialised Shots, Rapid Reload |
| 40 | 39 | 4 | Hard to Kill, Reusable Ammunition, Full Salvo, Ricochet |
| 60 | 59 | 6 | Backup Plan, Lockdown, Fearful Paralysis. Spirit → A Solid Plan |
| 80 | 79 | 8 | Accuracy, movement, armour and evasion. Armour and Evasion → Polish That Gear |
| 100 | 99 | 8 | Precision Salvo, Catalysis, Biting Frost |
| 100-plus | 123 | 8 | Optional extra reward points at level 100. Stop at your actual budget |

Trial and quest points depend on progress. Use the next file for extra points. Choose Strength and Dexterity travel nodes to meet gear and gem requirements. Follow the connected route from Mercenary start. Don't refund blindly if your current tree differs.

## Play the build

Use one crossbow. Bind **Fire Crossbow** independently from both ammunition loads. Load Permafrost Bolts with Cold Attunement and Elemental Armament I, fire until frozen, then load Fragmentation Rounds with Rapid Attacks I and Double Barrel I and fire at the frozen target. Swap back for the next pack. On bosses keep firing Permafrost if freeze is slow. Try Freezing Mark when available. Herald of Ice is optional if Spirit permits. Upgrade supports as they become available, keeping the mana cost sustainable.

## Gear checks

- **25** · Try standard [Grip of Winter](https://www.poe2wiki.net/wiki/Grip_of_Winter) for freeze buildup or [Goldrim](https://www.poe2wiki.net/wiki/Goldrim) for missing resists. Keep a stronger rare crossbow unless Mist Whisper improves clear.
- **26+** · [Thief's Torment](https://www.poe2wiki.net/wiki/Thief%27s_Torment) helps sustained attack hits if mana is a problem. Compare against both rings together because the other slot becomes unusable.
- **38** · Check the exact variant of [Mist Whisper](https://poe2db.tw/us/Mist_Whisper) or [Grip of Winter](https://poe2db.tw/us/Grip_of_Winter). Compare damage on bosses without mana on kill. Ordinary and special bases differ.
- **55–100** · Consider [Ingenuity](https://poe2db.tw/us/Ingenuity) only with two strong rare rings. Protect life, attributes and elemental resistances. Aim for 75% elemental resists by maps. Do not force a unique into a good rare slot.

## Path of Building Community for PoE 2

Optional. Save [Josh-Tactician.xml](Josh-Tactician.xml) in your PoB 2 Builds folder. Open it from the build list and use the tree selector. The six trees share a level 25 example character with a plain Varnished Crossbow. Change level, gem levels, equipment, trial progress and enemy settings yourself. Compare single targets and conditional frozen hits separately. The XML is for PoB only.

Generated with PoB's 1.0 tree and game exporter. The in-game files retain both ammunition groups with starter supports and omit the default attack and placeholder equipment. Checked the exported passives against the proposed paths. No access to your character or live trade prices. Unofficial fan tool.

[In-game planner instructions](https://outputlag.com/guides/path-of-exile-2-build-planner-import-build-1-0/) · [Tactician](https://poe2db.tw/us/Tactician) · [Permafrost](https://poe2db.tw/us/Permafrost_Bolts) · [Fragmentation](https://poe2db.tw/us/Fragmentation_Rounds)
