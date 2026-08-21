using EldenUI.Managers;
using EldenUI.Attributes;

namespace EldenUI.Bridges {
    class TerminalBridge {
        [OnAwake]
        public static void Initialize() {
            new Terminal.ConsoleCommand("eldenui", "debug commands for the EldenUI mod", delegate (Terminal.ConsoleEventArgs args) {
                if (args.Length <= 1) {
                    args.Context.AddString("");
                    args.Context.AddString("WELCOME TO ELDENUI!");
                    args.Context.AddString("-List of available commands-");
                    args.Context.AddString("eldenui reload - Re-reads the enitre EldenUI's config file.");
                    args.Context.AddString("eldenui enable/disable - enables or disables EldenUI's effects on the user interface.");
                    args.Context.AddString("eldenui variables - lists all variables availbale to the plugin's XML engine.");
                    args.Context.AddString("-End of list-");
                    return;
                }

                switch (args[1]) {
                    case "reload":
                        ConfigurationManager.Reload();
                        args.Context.AddString("EldenUI reloaded.");
                        return;
                    case "enable":
                        UIManager.DisableVanillaHUD();
                        args.Context.AddString("EldenUI enabled.");
                        return;
                    case "disable":
                        UIManager.EnableVanillaHUD();
                        args.Context.AddString("EldenUI disabled.");
                        return;
                    case "variables":
                        LogManager.LogWarning("Available XML variables:");
                        foreach (var v in Templates.TemplateVariables.Variables) {
                            args.Context.AddString("\"" + v.Key + "\": " + v.Value.ToString());
                        }
                        return;
                    default:
                        args.Context.AddString("EldenUI error: Incorrect syntax!");
                        return;
                }
            });
        }
    }
}
