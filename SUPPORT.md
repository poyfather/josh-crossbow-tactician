# Troubleshooting

| Symptom | Try this |
| --- | --- |
| No plan in the passive tree | Open shell:Personal with Win + R. Confirm My Games → Path of Exile 2 → BuildPlanner contains Josh-25.build directly. Enable file extensions and restart the game |
| Old plan still appears | Existing files are preserved. Back up the affected Josh plan and move it aside before reinstalling |
| Windows blocks the executable | Extract the GitHub ZIP and open Josh.html in a browser. Use [manual install](README.md#install-the-in-game-plans-on-windows) |
| XML fails to load | Use Path of Building Community for PoE 2 with tree 1.0 support. The game accepts .build files |
| No damage after switching | Bind Fire Crossbow separately. Confirm the ammunition icon and test firing one bolt |
| Gear result looks wrong | Use the same ammo, enemy and conditions on each side. Include the whole magazine's cost. [Reproduce the sample](docs/GEAR.md) |
| Progress disappeared | Use the same browser and page path. Restore your exported JSON from Install & save |

[Report a reproducible issue](https://github.com/poyfather/josh-crossbow-tactician/issues/new) with OS, game and PoB versions, checkpoint, steps, expected behavior and observed result. Redact player names, account IDs and file paths. See [security guidance](SECURITY.md) for sensitive issues.
