# Architecture

[Overview](README.md) · [Maintenance](CONTRIBUTING.md)

| Component | Contract |
| --- | --- |
| Josh-Tactician.xml | PoB 2 tree 1.0, Mercenary1, six cumulative specs and a level 25 example item set |
| Josh-*.build | UTF-8 JSON for the game. Two ammunition groups, starter supports, shared nodes, two start nodes and no required inventory |
| Josh.html | One offline page. Contains ordered nodes, adjacency, positions, ascendancy order, references and base64 copies of all seven plans |
| Launcher.cs | Reads embedded resources. Writes the page in LocalApplicationData. Optional copy to the Windows Documents known folder uses CreateNew |
| build.cmd | Compiles the standalone Windows GUI with .NET Framework and runs the extraction check |
| verify.mjs | Runs the real page script with a small DOM fixture and checks file parity, calculations and representative routes |

## Data flow

PoB export → reviewed game plans → embedded download copies → Windows resources. The HTML uses numeric tree IDs for the map. The game files use string IDs from the same tree data. Both contain a class start and an ascendancy start outside the point budget.

The planner adds level minus one to earned bonus points, clamps the regular budget to 24–123 and tracks trial choices separately. Coordinates are transformed to fit a square SVG. Gold means upcoming. Gear estimates use independent, steady-state magazine cycles. [See the math](docs/GEAR.md).

## Storage

The page saves editable inputs to browser local storage under `josh.frost.1`. A JSON export contains those fields, including notes. Imports restore known string fields only. The HTML and executable make no background requests. Following a reference opens a third-party site. The app does not read game memory, modify gear, inspect accounts or submit trades.
