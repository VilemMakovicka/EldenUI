using EldenUI.Managers;
using EldenUI.Attributes;
using UnityEngine;
using System.Collections.Generic;
using System;
using System.Linq;
using UnityEngine.UI;
using TMPro;

using static Terminal;

namespace EldenUI.Bridges {
    public static class TerminalBridge {
        static ScrollRect scrollRect;
        static TextMeshProUGUI textContent;
        static bool hasChangedConsoleLooks = false;


        [OnSceneChanged]
        public static void ChangeConsoleLooks(string sceneName) {
            if(sceneName != SceneNames.MainMenu || hasChangedConsoleLooks) return;

            /// This needs to be changed. I absolutely despise everything about this entire method.
            LogManager.LogInfo("Changing console looks");

            if(Console.instance == null) {
                LogManager.LogWarning("[0] Failed to change console's looks since the Console does not have an instance yet.");
                return;
            }

            GameObject ConsoleObject = Console.instance.gameObject;

            GameObject ConsoleContainer = ConsoleObject.transform.Find("Image").gameObject;
            if(ConsoleContainer == null) {
                LogManager.LogWarning("[1] Failed to change console's looks since the Console Container was not found.");
                return;
            }

            RectTransform ConsoleContainerTransform = ConsoleContainer.GetComponent<RectTransform>();
            ConsoleContainer.AddComponent<Mask>();
            scrollRect = ConsoleContainer.AddComponent<ScrollRect>();

            GameObject ConsoleInput = ConsoleContainer.transform.Find("ConsoleInput").gameObject;
            if(ConsoleInput == null) {
                LogManager.LogWarning("[2] Failed to change console's looks since the Console Input was not found.");
                return;
            }

            RectTransform ConsoleInputTransform = ConsoleInput.GetComponent<RectTransform>();

            Image ConsoleInputImage = ConsoleInput.GetComponent<Image>();
                ConsoleInputImage.enabled = true;
                ConsoleInputImage.color = Color.black;
                ConsoleInputTransform.anchoredPosition = Vector2.zero;
                ConsoleInputTransform.sizeDelta = new Vector2(0, 25);
                ConsoleInputTransform.pivot = new Vector2(0.5f, 0);

            GameObject ConsoleViewport = new GameObject("Viewport", typeof(RectTransform));

            RectTransform ConsoleViewportTransform = ConsoleViewport.GetComponent<RectTransform>();
                ConsoleViewportTransform.SetParent(ConsoleContainerTransform);
                ConsoleViewportTransform.anchorMin = Vector2.zero;
                ConsoleViewportTransform.anchorMax = Vector2.one;
                ConsoleViewportTransform.sizeDelta = Vector2.zero;
                ConsoleViewportTransform.anchoredPosition = Vector2.zero;
                ConsoleViewportTransform.offsetMin = new Vector2(0, 25);

            GameObject ConsoleContent = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));

            RectTransform ConsoleContentTransform = ConsoleContent.GetComponent<RectTransform>();
                ConsoleContentTransform.SetParent(ConsoleViewportTransform);
                ConsoleContentTransform.anchoredPosition = Vector2.zero;
                ConsoleContentTransform.sizeDelta = new Vector2(1920, 1080);

            VerticalLayoutGroup layoutGroup = ConsoleContent.GetComponent<VerticalLayoutGroup>();
                layoutGroup.childControlHeight = true;
                layoutGroup.childControlWidth = true;
                layoutGroup.childForceExpandHeight = false;
                layoutGroup.childForceExpandWidth = true;

            ContentSizeFitter cc_csf = ConsoleContent.GetComponent<ContentSizeFitter>();
                cc_csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
                cc_csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

            GameObject ConsoleText = ConsoleContainer.transform.Find("Text").gameObject;
            if(ConsoleText == null) {
                LogManager.LogWarning("[3] Failed to change console's looks since the Console Text was not found.");
                return;
            }

            RectTransform ConsoleTextTransform = ConsoleText.GetComponent<RectTransform>();
                ConsoleTextTransform.SetParent(ConsoleContentTransform);
                ConsoleTextTransform.sizeDelta = Vector2.zero;
                ConsoleTextTransform.anchoredPosition = Vector2.zero;
            textContent = ConsoleText.GetComponent<TextMeshProUGUI>();

            scrollRect.content = ConsoleContent.GetComponent<RectTransform>();
            scrollRect.viewport = ConsoleViewport.GetComponent<RectTransform>();

            scrollRect.movementType = ScrollRect.MovementType.Clamped;
            scrollRect.scrollSensitivity = 100;
            scrollRect.horizontal = false;

            ConsoleViewportTransform.SetAsFirstSibling();

            static void ChangeFont(TMP_FontAsset font) {
                textContent.font = font;
                textContent.fontStyle = FontStyles.Normal;
            }

            ChangeFont(AssetManager.GetFont("jetbrainsmono_regular"));
            scrollRect.verticalNormalizedPosition = 0;

            hasChangedConsoleLooks = true;
        }

        static string previousContent = "";
        /// <summary>
        /// When the content of the console viewport is different than the content in the last frame, scroll down automatically.
        /// </summary>
        [OnUpdate]
        public static void UpdateConsoleScrollPosition() {
            if(Console.instance == null) {
                LogManager.LogWarning("Failed to update scroll position because the Console Instance is null!");
                return;
            }
            var textContentObject = Console.instance.gameObject.transform.Find("Image/Viewport/Text");
            if(Console.instance == null) {
                LogManager.LogWarning("Failed to update scroll position because the Text Content GameObject is null!");
                return;
            }
            textContent = textContentObject.gameObject.GetComponent<TextMeshProUGUI>();

            if(textContent == null) {
                LogManager.LogWarning("Failed to update scroll position because the Text Content of the console is null!");
                return;
            }
            if(scrollRect == null) {
                LogManager.LogWarning("Failed to update scroll position because the Ccroll Rect of the console is null!");
                return;
            }
            string currentContent = textContent.text;
            if (currentContent != previousContent) {
                previousContent = currentContent;
                //LayoutRebuilder.ForceRebuildLayoutImmediate(textContent.GetComponentInParent<RectTransform>());
                scrollRect.verticalNormalizedPosition = 0;
                //scrollRect.normalizedPosition = new Vector2(0, 0);
            }
        }

        [OnAwake]
        public static void Initialize() {

            /// The main EldenUI command -> "eldenui ..."
            new ConsoleCommand("eldenui", "debug commands for the EldenUI mod", delegate (ConsoleEventArgs args) {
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
                    int[] columnWidths = Enumerable.Repeat(0, header.Length).ToArray();

                    string dividerLine = "";
                    string headerLine = "";

                    for (int column = 0; column < header.Length; column++) {
                        foreach (var row in contents) {
                            columnWidths[column] = Mathf.Max(columnWidths[column], row[column].Length);
                        }

                        dividerLine += new string(dividerV, columnWidths[column]) + dividerH;
                        headerLine += header[column].PadRight(columnWidths[column]) + dividerH;
                    }

                    WriteLine(dividerLine);
                    WriteLine(headerLine);
                    WriteLine(dividerLine);

                    for (int row = 0; row < contents.Count; row++) {
                        string rowContents = "";

                        for (int col = 0; col < header.Length; col++) {
                            rowContents += contents[row][col].PadRight(columnWidths[col]) + dividerH;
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
                        WriteLine(Templates.TemplateVariables.Variables.ToString());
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
                    WriteLine($"Current platform: {ProgramConfiguration.Platform}");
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
