using Verse;

namespace ResearchWhatever
{
    public enum ResearchWhateverItemMode { rwiDefault, rwiRegular, rwiLow, rwiIgnore }
    public class ResearchWhateverExtansion : DefModExtension
    {
        public bool ignore = false;
        public bool lowPriority = false;
        public ResearchWhateverItemMode Mode { get { return ignore ? ResearchWhateverItemMode.rwiIgnore : lowPriority ? ResearchWhateverItemMode.rwiLow : ResearchWhateverItemMode.rwiDefault; } }
    }
    public class ResearchWhateverModule : DefModExtension
    {
        public ResearchWhateverItemMode mode = ResearchWhateverItemMode.rwiDefault;
    }
}
