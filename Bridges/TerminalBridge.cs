using EldenUI.Managers;
using EldenUI.Attributes;
using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.Events;
using System.Linq;

namespace EldenUI.Bridges {
    class TerminalBridge {
        [OnAwake]
        public static void Initialize() {
            new Terminal.ConsoleCommand("eldenui", "debug commands for the EldenUI mod", delegate (Terminal.ConsoleEventArgs args) {
                ChangeFont(Managers.AssetManager.Assets.JetBrainsMonoFont.Value);

                if (args.Length <= 1) {
                    args.Context.AddString("");
                    args.Context.AddString("WELCOME TO ELDENUI!");
                    args.Context.AddString("");

                    string[] tableHeader = { "Command", "Description" };
                    List<string>[] tableContents = {
                        new List<string> {
                            "eldenui reload",
                            "eldenui enable/disable",
                            "eldenui variables"
                        }, 
                        new List<string> {
                            "Re-reads the entire EldenUI's config file.",
                            "enables or disables EldenUI's effects on the user interface.",
                            "lists all variables availbale to the plugin's XML engine."
                        }
                    };
                    DrawTable(args.Context.AddString, tableHeader, tableContents);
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
                        string[] tableHeader = { "Key", "Type", "Value" };
                        List<string>[] tableContents = { new List<string>(), new List<string>(), new List<string>() };

                        foreach (var v in Templates.TemplateVariables.Variables) {
                            tableContents[0].Add(v.Key.ToString());
                            tableContents[1].Add(v.Value.GetType().ToString());
                            tableContents[2].Add(v.Value.ToString());
                        }

                        DrawTable(args.Context.AddString, tableHeader, tableContents);
                        return;
                    case "build":
                        if(args.Length <= 2) {
                            args.Context.AddString("eldenui build *template name* can be used to show a specific XML template");
                            return;
                        }

                        string b_templatePath = args[2];
                        try { Templates.TemplateManager.BuildTemplate(b_templatePath); }
                        catch { args.Context.AddString($"template \"{args[2]}\" does not exist!"); }
                        return;
                    case "destroy":
                        if (args.Length <= 2) {
                            args.Context.AddString("eldenui build *template name* can be used to hide a visible XML template");
                            return;
                        }

                        string d_templatePath = args[2];
                        if (Templates.TemplateManager.TemplateExists(d_templatePath)) {
                            Templates.TemplateManager.DestroyTemplate(d_templatePath);
                        }
                        return;
                    default:
                        args.Context.AddString("EldenUI error: Incorrect syntax!");
                        return;
                }
            });
        }

        private static void DrawTable(Action<string> printFunction, string[] header, List<string>[] contents) {
            string dividerH = "   ";
            char   dividerV = '-';
            int[] columnWidth = Enumerable.Repeat(0, header.Length).ToArray();

            string dividerLine = "";
            string headerLine = "";

            for (int col = 0; col < header.Length; col++) {
                foreach (var cell in contents[col]) {
                    columnWidth[col] = Mathf.Max(columnWidth[col], cell.Length);
                }

                dividerLine += new string(dividerV, columnWidth[col]) + dividerH;
                headerLine += header[col].PadRight(columnWidth[col]) + dividerH;
            }

            printFunction(dividerLine);
            printFunction(headerLine);
            printFunction(dividerLine);

            for (int row = 0; row < contents[0].Count; row++) {
                string rowContents = "";

                for (int col = 0; col < header.Length; col++) {
                    rowContents += contents[col][row].PadRight(columnWidth[col]) + dividerH;
                }

                printFunction(rowContents);
            }

            printFunction(dividerLine);
        }

        public static void ChangeFont(TMPro.TMP_FontAsset font) {
            TMPro.TextMeshProUGUI component = GameObject.Find("_Console(Clone)/Image/Text").GetComponent<TMPro.TextMeshProUGUI>();
            component.font = font;
            component.fontStyle = TMPro.FontStyles.Normal;
        }
    }
}
