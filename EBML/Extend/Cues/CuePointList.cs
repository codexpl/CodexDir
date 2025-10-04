using CodexDir.VINT;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.EBML.Extend {
 public class CuePointList {

            public List<CuePoint> Items { get; private set; } = new List<CuePoint>();
            public int Count { get { return Items.Count; } }
            public List<string> ValidationIssues { get; private set; } = new List<string>();

            public CuePointList(byte[] src)
            {
                var cuesElement = new VINTElement(EBMLConst.CUES_ID, src);
                if (cuesElement.State > StateCode.WARNING) return;

                var cueElements = VINTElement.GetVINTElementList(CuePoint.CUE_POINT_ID, cuesElement.Data);
                foreach (var ve in cueElements)
                {
                    var cp = new CuePoint(ve);
                    if (cp.State == StateCode.SUCCESS)
                        Items.Add(cp);
                }

                ValidateSequence();
            }

            private void ValidateSequence()
            {
                for (int i = 0; i < Items.Count - 1; i++)
                {
                    var current = Items[i];
                    var next = Items[i + 1];

                    long expectedNextIdIndex = current.DataIndex + current.DataLength;
                    long actualNextIdIndex = next.IdIndex;

                    if (expectedNextIdIndex != actualNextIdIndex)
                    {
                        ValidationIssues.Add($"âš ď¸Ź CuePoint #{i} ends at {expectedNextIdIndex}, next starts at {actualNextIdIndex} â†’ rĂłĹĽnica: {actualNextIdIndex - expectedNextIdIndex}");
                    }
                }
            }

    }
}
