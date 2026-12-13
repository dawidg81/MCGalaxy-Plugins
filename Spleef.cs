using System;
using System.Threading;
using MCGalaxy;
using MCGalaxy.Commands;
using MCGalaxy.Games;

namespace Spleef {
  public sealed class SpleefPlugin : Plugin {
    public override string name { get { return "Spleef"; } }
    public override string creator { get { return "dawidg81"; } }
    public override string MCGalaxy_Version { get { return "1.9.5.4"; } }

    public override void Load(bool startup) {
      Command.Register(new CmdSpleef());
      SpleefGame game = SpleefGame.Instance;
      game.AutoStart();
    }

    public override void Unload(bool shutdown) {
      Command.Unregister(Command.Find("Spleef"));
      SpleefGame game = SpleefGame.Instance;
      if (game.Running) game.End();
    }
  }

  public partial class SpleefGame : RoundsGame {
    public VolatileArray<Player> Players = new VolatileArray<Player>();
    public VolatileArray<Player> Remaining = new VolatileArray<Player>();

    public override string GameName { get {return "Spleef";} }
    protected override string WelcomeMessage {
      get { return "&aSpleef &Sis running! Type &T/Spl join &Sto join"; }
    }

    public static SpleefGame Instance = new SpleefGame();
    public SpleefGame() { Picker = new SimpleLevelPicker(); }

    protected override List<Player> GetPlayers() { return Map.getPlayers(); }
  }

  public class CmdSpleef : Command {
    public override string name { get { return "Spleef"; }}
    public override string shortcut { get { return "Spl"; }}
    public override string type { get { return "Games"; }}
    
    public override LevelPermission defaultRank { get { return LevelPermission.Guest; }}
    public override CommandPerm[] ExtraPerms {
      get { return new[] {new CommandPerm(LevelPermission.Operator, "can manage Spleef")}; }
    }


    public override void Use(Player p, string message, CommandData data) {
      if (message.CaselessEq("join")) {
        HandleJoin(p, SpleefGame.instance)
      }
    }

    public override void Help(Player p) {
      p.Message("%T/Spl start %H- starts Spleef");
      p.Message("%T/Spl join %H- join a running Spleef game");
    }
  }
}
