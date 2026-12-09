using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace ResearchWhatever.Patches
{
    [HarmonyPatch(typeof(MainTabWindow_Research), "DrawContentSource")]
    public static class MainTabWindow_Research_DrawContentSource_ResearchWhateverPatch
    {
        public static void Postfix(ref float __result, ref Rect rect, ResearchProjectDef project)
        {
            var yMin = rect.yMin;
            if(__result != 0f) rect.yMin += 24f;
            Rect subrect = new(rect.x, rect.yMin, rect.width, 24f);
            ResearchWhateverModule module = project.GetModExtension<ResearchWhateverModule>();
            ResearchWhateverExtansion ext = project.GetModExtension<ResearchWhateverExtansion>();
            ResearchWhateverItemMode mode;// = ResearchWhateverItemMode.rwiDefault;
            if (module != null && module.mode != ResearchWhateverItemMode.rwiDefault) mode = module.mode;
            else if (ext != null) mode = ext.Mode;
            else mode = ResearchWhateverItemMode.rwiDefault;
            string labelText = "";
            switch (mode)
            {
                case ResearchWhateverItemMode.rwiDefault:
                    {
                        labelText = "ResearchWhateverModeDefaultLabel".Translate();
                        break;
                    }
                case ResearchWhateverItemMode.rwiRegular:
                    {
                        labelText = "ResearchWhateverModeRegularLabel".Translate();
                        break;
                    }
                case ResearchWhateverItemMode.rwiLow:
                    {
                        labelText = "ResearchWhateverModeLowLabel".Translate();
                        break;
                    }
                case ResearchWhateverItemMode.rwiIgnore:
                    {
                        labelText = "ResearchWhateverModeIgnoreLabel".Translate();
                        break;
                    }
            }

            if (Widgets.ButtonText(subrect, "ResearchWhateverModeLabel".Translate() + ": " + labelText.CapitalizeFirst(), false))
            {
                List <FloatMenuOption> list =
                [
                    new FloatMenuOption("ResearchWhateverModeDefaultLabel".Translate().CapitalizeFirst(), delegate ()
                    {
                        module?.mode = ResearchWhateverItemMode.rwiDefault;
                    }),
                    new FloatMenuOption("ResearchWhateverModeRegularLabel".Translate().CapitalizeFirst(), delegate ()
                    {
                        if(module == null)
                        {
                            module = new();
                            project.modExtensions ??= [];
                            project.modExtensions.Add(module);
                        }
                            module.mode = ResearchWhateverItemMode.rwiRegular;
                    }),
                    new FloatMenuOption("ResearchWhateverModeLowLabel".Translate().CapitalizeFirst(), delegate ()
                    {
                        if(module == null)
                        {
                            module = new();
                            project.modExtensions ??= [];
                            project.modExtensions.Add(module);
                        }
                        module.mode = ResearchWhateverItemMode.rwiLow;
                    }),
                    new FloatMenuOption("ResearchWhateverModeIgnoreLabel".Translate().CapitalizeFirst(), delegate ()
                    {
                        if(module == null)
                        {
                            module = new();
                            project.modExtensions ??= [];
                            project.modExtensions.Add(module);
                        }
                        module.mode = ResearchWhateverItemMode.rwiIgnore;
                    }),
                ];
                FloatMenu floatMenu = new(list)
                {
                    vanishIfMouseDistant = true
                };
                Find.WindowStack.Add(floatMenu);
            }
            rect.yMin += subrect.height;
            __result += rect.yMin - yMin;
        }
    }
}
