using System.Collections.Generic;
using System.Linq;
using Verse;
using RimWorld;

namespace ResearchWhatever
{
    public enum ResearchWhateverNotifyMode { rwnDefault, rwnLetter, rwnNotice, rwnMute }
    public enum ResearchWhateverStudyMode { rwsToggleOffIfDone, rwsDefaultIfDone, rwsDefault }
    public class ResearchWhateverGameComp : GameComponent
    {
        public ResearchWhateverGameComp()
        {
        }
        public ResearchWhateverGameComp(Game game)
        {
        }
        public override void ExposeData()
        {
            Scribe_Values.Look(ref notifyMode, "NotifyMode");
            Scribe_Values.Look(ref studyMode, "StudyMode", ResearchWhateverStudyMode.rwsToggleOffIfDone);
            foreach (var project in DefDatabase<ResearchProjectDef>.AllDefsListForReading)
            {
                ResearchWhateverModule module = project.GetModExtension<ResearchWhateverModule>();
                ResearchWhateverItemMode mode;
                if (module == null) mode = ResearchWhateverItemMode.rwiDefault;
                else mode = module.mode;
                Scribe_Values.Look(ref mode, "RWI." + project.defName, ResearchWhateverItemMode.rwiDefault);
                if(module != null) module.mode = mode;
                else if (mode != ResearchWhateverItemMode.rwiDefault)
                {
                    module = new();
                    project.modExtensions ??= [];
                    project.modExtensions.Add(module);
                    module.mode = mode;
                }
            }
        }
        private ResearchWhateverNotifyMode notifyMode = ResearchWhateverNotifyMode.rwnDefault;
        private ResearchWhateverStudyMode studyMode = ResearchWhateverStudyMode.rwsToggleOffIfDone;
        public ResearchWhateverNotifyMode NotifyMode { get { return notifyMode; } set { notifyMode = value; } }
        public ResearchWhateverStudyMode StudyMode { get { return studyMode; } set { studyMode = value; } }
    }
}
