# MCGalaxy Plugins

This repository contains a small collection of own-made, non-vibe-coded C# plugins for the MCGalaxy server software of ClassiCube ecosystem.

Every plugin is a single C# source file.

To apply a plugin on your MCGalaxy server, run these commands in the server console or game chat:
* `/plugin compile [plugin file name without .cs]` - turns the C# source file (`.cs`) into a `.dll` binary file.
* `/plugin load [binary dll file name without .dll]` - compiles the binary plugin into the server.

## Games

### Spleef

Plugin name: *Spleef*
For version: `1.9.5.4`

Spleef plugin adds The Spleef mini-game to the server.

Spleef is a classic mini-game originating from the earliest multiplayer Minecraft versions.
Players are on an arena, breaking blocks under each other to make opponents fall. The last player standing wins.

#### Commands

* `/Spleef` (alias: `/spl`)
  * `/Spleef join` - joins a running Spleef game.
  * `/Spleef leave` - quits a Spleef game.
  * `/Spleef status` (alias: `info`) - show parameters of current Spleef game.

  * `/Spleef start` - start a new Spleef game.
  * `/Spleef end` - mark a running round as ended gracefully.
  * `/Spleef stop` - force stop a running Spleef game.
