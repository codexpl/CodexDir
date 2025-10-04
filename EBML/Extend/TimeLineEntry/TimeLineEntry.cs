using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.EBML.Extend {
    public class TimeLineEntry {
            public int      RealTime            { get; set; }
            public int      ClusterTimecode     { get; set; }
            public int      BlockOffset         { get; set; }


            public static List<TimeLineEntry> GetTimeline( List<Cluster> Clusters )  {
                var timeline = Clusters
                    .SelectMany(cluster => cluster.Blocks.Select(block => new TimeLineEntry {
                        RealTime = cluster.Timecode + block.TimecodeOffset,
                        ClusterTimecode = cluster.Timecode,
                        BlockOffset = block.TimecodeOffset
                    }))
                    .OrderBy(entry => entry.RealTime)
                    .ToList();

                return timeline;
            }

    }  
}
