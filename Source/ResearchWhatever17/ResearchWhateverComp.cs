using System.Collections.Generic;
using Verse;
using RimWorld;
using UnityEngine;

namespace ResearchWhatever
{
    public enum ResearchWhateverMode { rwmNone, rwmDefault, rwmRandom }
    public class ResearchWhateverComp : ThingComp
    {
        public bool Active
        {
            get { return parent?.Faction == Faction.OfPlayer && active; }
        //    set { if (value == active) return; active = value; }
        }

        public ResearchWhateverMode Mode
        {
            get { return mode; }
            set { mode = value; active = mode != ResearchWhateverMode.rwmNone; }
        }


        public override void PostExposeData()
        {
            Scribe_Values.Look(ref active, "active", true, false);
            Scribe_Values.Look(ref mode, "mode", ResearchWhateverMode.rwmDefault, false);
            if (active && mode == ResearchWhateverMode.rwmNone) mode = ResearchWhateverMode.rwmDefault;
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            if (parent?.Faction != Faction.OfPlayer)
                yield break;
            //
            Command_Toggle command_Toggle = new()
            {
                defaultLabel = "CommandResearchWhateverToggleLabel".Translate(),
                icon = TexCommand.OpenLinkedQuestTex,
                isActive = (() => active),
                toggleAction = delegate ()
                    {
                        if (Event.current.button == 0)
                        {
                            List<FloatMenuOption> list =
                            [
                                new FloatMenuOption("CommandResearchWhateverToggleModeDefault".Translate().CapitalizeFirst(), delegate ()
                                {
                                    Mode = ResearchWhateverMode.rwmDefault;
                                }),
                                new FloatMenuOption("CommandResearchWhateverToggleModeRandom".Translate().CapitalizeFirst(), delegate ()
                                {
                                    Mode = ResearchWhateverMode.rwmRandom;
                                }),
                                new FloatMenuOption("CommandResearchWhateverToggleModeNone".Translate().CapitalizeFirst(), delegate ()
                                {
                                    Mode = ResearchWhateverMode.rwmNone;
                                }),
                            ];
                            FloatMenu floatMenu = new(list)
                            {
                                vanishIfMouseDistant = true
                            };
                            Find.WindowStack.Add(floatMenu);
                        }
                        else if (Event.current.button == 1)
                        {
                            var comp = Current.Game.GetComponent<ResearchWhateverGameComp>();
                            List<FloatMenuOption> list =
                            [
                                new FloatMenuOption("CommandResearchWhateverToggleDefault".Translate().CapitalizeFirst(), delegate ()
                                {
                                    comp.NotifyMode = ResearchWhateverNotifyMode.rwnDefault;
                                }),
                                new FloatMenuOption("CommandResearchWhateverToggleLetter".Translate().CapitalizeFirst(), delegate ()
                                {
                                    comp.NotifyMode = ResearchWhateverNotifyMode.rwnLetter;
                                }),
                                new FloatMenuOption("CommandResearchWhateverToggleNotice".Translate().CapitalizeFirst(), delegate ()
                                {
                                    comp.NotifyMode = ResearchWhateverNotifyMode.rwnNotice;
                                }),
                                new FloatMenuOption("CommandResearchWhateverToggleMute".Translate().CapitalizeFirst(), delegate ()
                                {
                                    comp.NotifyMode = ResearchWhateverNotifyMode.rwnMute;
                                }),
                            ];
                            FloatMenu floatMenu = new(list)
                            {
                                vanishIfMouseDistant = true
                            };
                            Find.WindowStack.Add(floatMenu);
                        }
                    }
            };
            if (Active)
            {
                command_Toggle.defaultDesc = "CommandResearchWhateverToggleDescActive".Translate();
            }
            else
            {
                command_Toggle.defaultDesc = "CommandResearchWhateverToggleDescInactive".Translate();
            }
            yield return command_Toggle;
            yield break;
        }

        private bool active = true;
        private ResearchWhateverMode mode = ResearchWhateverMode.rwmDefault;
    }


}
