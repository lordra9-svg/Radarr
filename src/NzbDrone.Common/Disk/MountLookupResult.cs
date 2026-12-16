using System.Collections.Generic;

namespace NzbDrone.Common.Disk
{
    public class MountLookupResult
    {
        public Dictionary<string, IMount> Mounts { get; }
        public bool IsComplete { get; }

        public MountLookupResult(Dictionary<string, IMount> mounts, bool isComplete)
        {
            Mounts = mounts;
            IsComplete = isComplete;
        }
    }
}
