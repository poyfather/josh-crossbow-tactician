# Contributing

Start with [architecture](ARCHITECTURE.md) and the [player guide](docs/START-HERE.md). Keep a clean checkout. Do not commit your own character exports, logs or progress backups.

## Change a checkpoint

1. Work in a copy of the public XML in Path of Building Community for PoE 2. Match the game tree version. Verify connected nodes, earned trial points and travel attributes.
2. Export the affected specs through PoB's in-game Build Planner export. Keep the two ammunition groups and starter support IDs. Omit optional gear, personal fields and the default attack. Check the count includes both starts.
3. Synchronize the ordered path and embedded downloads in Josh.html. Run `node verify.mjs` with Node 20 or later. Run `build.cmd` from a Windows command prompt. It invokes the compiler and runs `Josh.exe --check` in a temporary directory.
4. Open Josh.html in a browser. Follow [the worked example](docs/GEAR.md). Inspect the map at 25 and 100, export progress, reload and restore. For a real-client test use a separate empty profile. Never replace another player's plans.
5. Update the README checksum with `Get-FileHash .\Josh.exe`, record the game and tool versions in the changelog and describe any checks you could not run.

## Pull request checklist

- Explain what changed, which checkpoint it affects and the in-game symptom.
- Cite game data for gem or item changes. Label assumptions and example stats.
- Keep public paths and manual installation working. No administrator access or automation.
- Report exact test results, plus any deferred live-client verification.
