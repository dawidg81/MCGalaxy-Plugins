using System;
using MCGalaxy;
using MCGalaxy.Commands;
using MCGalaxy.Games;

namespace Spleef {
  public sealed class DiceGame : Plugin {
    public override string name { get { return "Spleef"; } }
    public override string creator { get { return "dawidg81"; } }
    public override string MCGalaxy_Version { get { return "1.9.5.4"; } }

    public override void Load(bool startup) {
      Command.Register(new CmdSpleef());
      Chat.MessageGlobal("The Spleef game has been loaded.");
    }

    public override void Unload(bool shutdown) {
      Command.Unregister(Command.Find("spleef"));
      Chat.MessageGlobal("The Spleef game has been unloaded.");
    }
  }

  public class CmdSpleef : Command {
    public override string name { get { return "Spleef"; }}
    public override string shortcut { get { return "Spl"; }}
    public override string type { get { return "Games"; }}
    
    public override LevelPermission defaultRank { get { return LevelPermission.Guest; }}

    public override void Use(Player commandUser, string message) {
      Random random = new Random();

      int dice1 = random.Next(1, 6);
      int dice2 = random.Next(1, 6);

      int score = dice1 + dice2;

      commandUser.Message(commandUser.name + " has rolled " + dice1 +
      " and " + dice2 + " in Dice.");
      commandUser.Message("That's " + score + " points.");
    }

    public override void Help(Player p) {
      p.Message("%T/Spl start %H- starts Spleef");
    }
  }
}


