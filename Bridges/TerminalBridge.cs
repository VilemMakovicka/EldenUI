using EldenUI.Managers;
using EldenUI.Attributes;
using UnityEngine;
using System.Collections.Generic;
using System;
using System.Linq;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace EldenUI.Bridges {
    public static class TerminalBridge {
        [OnSceneChanged]
        public static void ChangeConsoleLooks(Scene scene) {
            if (scene.name == SceneNames.Loading) return;

            GameObject ConsoleObject = Console.instance.gameObject;

            GameObject ConsoleContainer = ConsoleObject.transform.Find("Image").gameObject;
            RectTransform ConsoleContainerTransform = ConsoleContainer.GetComponent<RectTransform>();
            ConsoleContainer.AddComponent<Mask>();
            ConsoleContainer.AddComponent<ScrollRect>();

            GameObject ConsoleViewport = new GameObject("Viewport");
            RectTransform ConsoleViewportTransform = ConsoleViewport.AddComponent<RectTransform>();
            ConsoleViewportTransform.SetParent(ConsoleContainerTransform);
            ConsoleViewportTransform.anchorMin = Vector2.zero;
            ConsoleViewportTransform.anchorMax = Vector2.one;
            ConsoleViewportTransform.sizeDelta = Vector2.zero;

            GameObject ConsoleContent = new GameObject("Content");
            RectTransform ConsoleContentTransform = ConsoleContent.AddComponent<RectTransform>();
            ConsoleContentTransform.SetParent(ConsoleViewportTransform);

            GameObject ConsoleText = ConsoleContainer.transform.Find("Text").gameObject;
            RectTransform ConsoleTextTransform = ConsoleText.GetComponent<RectTransform>();
            ConsoleTextTransform.SetParent(ConsoleViewportTransform);
            ScrollRect scrollRect = ConsoleContainer.GetComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.content = ConsoleContent.GetComponent<RectTransform>();
            scrollRect.viewport = ConsoleViewport.GetComponent<RectTransform>();

            void ChangeFont(TMPro.TMP_FontAsset font) {
                TMPro.TextMeshProUGUI component = ConsoleText.GetComponent<TMPro.TextMeshProUGUI>();
                component.font = font;
                component.fontStyle = TMPro.FontStyles.Normal;
            }

            ChangeFont(AssetManager.GetFont("jetbrainsmono_regular"));
        }

        [OnAwake]
        public static void Initialize() {

            /// The main EldenUI command -> "eldenui ..."
            new Terminal.ConsoleCommand("eldenui", "debug commands for the EldenUI mod", delegate (Terminal.ConsoleEventArgs args) {
                void WriteLine(string text) { 
                    args.Context.AddString(text); 
                }

                void WriteEmptyLine() {
                    args.Context.AddString("");
                }

                void DrawTable(string[] header, List<string[]> contents) {
                    string dividerH = "   ";
                    char dividerV = '-';

                    // Creates an array dynamically based off of how many columns header has.
                    int[] columnWidth = Enumerable.Repeat(0, header.Length).ToArray();

                    string dividerLine = "";
                    string headerLine = "";

                    for (int column = 0; column < header.Length; column++) {
                        foreach (var row in contents) {
                            columnWidth[column] = Mathf.Max(columnWidth[column], row[column].Length);
                        }

                        dividerLine += new string(dividerV, columnWidth[column]) + dividerH;
                        headerLine += header[column].PadRight(columnWidth[column]) + dividerH;
                    }

                    WriteLine(dividerLine);
                    WriteLine(headerLine);
                    WriteLine(dividerLine);

                    for (int row = 0; row < contents.Count; row++) {
                        string rowContents = "";

                        for (int col = 0; col < header.Length; col++) {
                            rowContents += contents[row][col].PadRight(columnWidth[col]) + dividerH;
                        }

                        WriteLine(rowContents);
                    }

                    WriteLine(dividerLine);
                }

                var subCommands = new Dictionary<string, (string Description, Action Action)> {
                    ["enable"] = ("Enables EldenUI's effects on the user interface.", () => {
                        UIManager.DisableVanillaHUD();
                    }),
                    ["disable"] = ("Disables EldenUI's effects on the user interface.", () => {
                        UIManager.EnableVanillaHUD();
                    }),
                    ["variables"] = ("Lists all variables availbale to the plugin's XML engine.", () => {
                        WriteLine(Templates.TemplateVariables.Vars.ToString());
                    }),
                    ["build"] = ("Builds a template with the specified name.", () => {
                        if (args.Length <= 2) {
                            args.Context.AddString("eldenui build *template name* can be used to show a specific XML template");
                            return;
                        }

                        string b_templatePath = args[2];
                        try { Templates.TemplateManager.BuildTemplate(b_templatePath); }
                        catch { args.Context.AddString($"template with the name \"{args[2]}\" does not exist!"); }
                    }),
                    ["destroy"] = ("Destroys an existing template with the specified name.", () => {
                        if (args.Length <= 2) {
                            args.Context.AddString("eldenui build *template name* can be used to hide a visible XML template");
                            return;
                        }

                        string d_templatePath = args[2];
                        if (Templates.TemplateManager.TemplateExists(d_templatePath)) {
                            Templates.TemplateManager.DestroyTemplate(d_templatePath);
                        }
                        else args.Context.AddString($"template with the name\"{args[2]}\" does not exist!");
                    }),
                };

                
                if (args.Length <= 1) {
                    WriteEmptyLine();
                    WriteLine("WELCOME TO ELDENUI!");
                    WriteLine($"Current build: {ProgramConfiguration.BuildNumber}");
                    WriteEmptyLine();

                    DrawTable( 
                        new string[] {"name", "description"}, 
                        subCommands.Keys.Zip(subCommands.Values, (a, b) => new string[] { a, b.Description }).ToList()
                    );

                    return;
                }

                if (subCommands.ContainsKey(args[1])) subCommands[args[1]].Action();
                else args.Context.AddString("EldenUI error: Incorrect syntax!");
            });
        }
    }
}
