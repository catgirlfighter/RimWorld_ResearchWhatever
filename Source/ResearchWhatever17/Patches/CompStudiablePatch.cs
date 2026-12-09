using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Text;
using Verse;

namespace ResearchWhatever.Patches
{
    [HarmonyPatch(typeof(CompStudiable), "CompGetGizmosExtra")]
    public static class CompStudiablePatch
    {
        public static void Postfix(ref IEnumerable<Gizmo> __result, CompStudiable __instance)
        {
            if (!__instance.EverStudiable()) return;
            var comp = Current.Game.GetComponent<ResearchWhateverGameComp>();
            if (comp == null) return;
            Command_Toggle command_Toggle = new()
            {
                defaultLabel = "CommandResearchWhateverAnomalyToggleLabel".Translate(),
                defaultDesc = comp.StudyMode == ResearchWhateverStudyMode.rwsDefault ? "CommandResearchWhateverAnomalyToggleOffDesc".Translate().CapitalizeFirst() : "CommandResearchWhateverAnomalyToggleOnDesc".Translate().CapitalizeFirst(),
                icon = TexCommand.OpenLinkedQuestTex,
                isActive = (() => comp.StudyMode != ResearchWhateverStudyMode.rwsDefault),
                toggleAction = delegate ()
                {
                    //comp.CancelStudyIfDone = !comp.CancelStudyIfDone;
                    List<FloatMenuOption> list =
                    [
                        new FloatMenuOption("CommandResearchWhateverAnomalyToggleStudyLabel".Translate().CapitalizeFirst(), delegate ()
                        {
                            comp.StudyMode = ResearchWhateverStudyMode.rwsToggleOffIfDone;
                        }),
                        new FloatMenuOption("CommandResearchWhateverAnomalyToggleStudyNonStopLabel".Translate().CapitalizeFirst(), delegate ()
                        {
                            comp.StudyMode = ResearchWhateverStudyMode.rwsDefaultIfDone;
                        }),
                        new FloatMenuOption("CommandResearchWhateverAnomalyToggleStudyNoneLabel".Translate().CapitalizeFirst(), delegate ()
                        {
                            comp.StudyMode = ResearchWhateverStudyMode.rwsDefault;
                        }),
                    ];
                    FloatMenu floatMenu = new(list)
                    {
                        vanishIfMouseDistant = true
                    };
                    Find.WindowStack.Add(floatMenu);
                }
            };
            __result = __result.Append(command_Toggle);
        }
    }
}
