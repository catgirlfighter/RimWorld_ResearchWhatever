using System.Linq;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.Sound;

namespace ResearchWhatever.Patches
{
    [HarmonyPatch(typeof(WorkGiver_Researcher), "ShouldSkip")]
    public static class WorkGiver_Researcher_ShouldSkip_ResearchWhateverPatch
    {
        public static bool Prefix(ref bool __result)
        {
            __result = false;
            return false;
        }
    }

    [HarmonyPatch(typeof(WorkGiver_Researcher), "PotentialWorkThingRequest", MethodType.Getter)]
    public static class WorkGiver_PotentialWorkThingRequest_ResearchWhateverPatch
    {
        public static bool Prefix(ref ThingRequest __result)
        {
            __result = ThingRequest.ForGroup(ThingRequestGroup.ResearchBench);
            return false;
        }
    }

    [HarmonyPatch(typeof(WorkGiver_Researcher), "HasJobOnThing")]
    public static class WorkGiver_Researcher_HasJobOnThing_ResearchWhateverPatch
    {
        private static ResearchWhateverItemMode ResearchMode(this ResearchProjectDef research)
        {
            ResearchWhateverModule module = research.GetModExtension<ResearchWhateverModule>();
            ResearchWhateverExtansion ext = research.GetModExtension<ResearchWhateverExtansion>();
            ResearchWhateverItemMode mode;
            if (module != null && module.mode != ResearchWhateverItemMode.rwiDefault) mode = module.mode;
            else if (ext != null) mode = ext.Mode;
            else mode = ResearchWhateverItemMode.rwiDefault;
            return mode;
        }
        
        private static bool CanBePicked(this ResearchProjectDef research, Building_ResearchBench bench)
        {
            return research.baseCost > 0f
                && research.CanStartNow
                && Find.Storyteller.difficulty.AllowedBy(research.hideWhen)
                && research.CanBeResearchedAt(bench, true)
                && research.ResearchMode() != ResearchWhateverItemMode.rwiIgnore;
        }

        internal static void Prefix(Pawn pawn, Thing t, bool forced)
        {
            ResearchProjectDef currentProj = Find.ResearchManager.GetProject();
            if (currentProj != null) return;
            if (t is not Building_ResearchBench bench) return;

            ResearchWhateverComp comp = bench.TryGetComp<ResearchWhateverComp>();

            if (comp == null || !comp.Active) return;

            List<ResearchProjectDef> projects = [.. from x in DefDatabase<ResearchProjectDef>.AllDefsListForReading
                where x.CanBePicked(bench)
                select x];

            if (projects.NullOrEmpty())
            {
                comp.Mode = ResearchWhateverMode.rwmNone;
                Messages.Message("ResearchWhateverNothingLeftToResearch".Translate(bench.Label).CapitalizeFirst(), new TargetInfo(bench.Position, bench.Map, false), MessageTypeDefOf.NeutralEvent);
                return;
            }
            if (comp.Mode == ResearchWhateverMode.rwmDefault)
                projects.SortBy(x => x.ResearchMode() == ResearchWhateverItemMode.rwiLow ? 1000000f + x.CostApparent - x.ProgressApparent : x.CostApparent - x.ProgressApparent);
            else
                projects.SortBy(x => x.ResearchMode() == ResearchWhateverItemMode.rwiLow ? 1000000f : 0f);

            ResearchProjectDef def = projects.First();
            SoundDefOf.ResearchStart.PlayOneShotOnCamera(null);
            Find.ResearchManager.SetCurrentProject(def);
            TutorSystem.Notify_Event("StartResearchProject");
            Messages.Message( "ResearchWhateverNewResearch".Translate(pawn.Name.ToStringFull, def.label).CapitalizeFirst(), new TargetInfo(bench.Position, bench.Map, false), MessageTypeDefOf.SilentInput);
        }
    }
}
