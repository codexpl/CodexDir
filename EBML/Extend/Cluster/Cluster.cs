using CodexDir.VINT;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace CodexDir.EBML.Extend {
public class Cluster
{
            public static readonly byte[] CLUSTER_ID            = new byte[] { 0x1F, 0x43, 0xB6, 0x75 };
            public static readonly byte[] CLUSTER_TIMECODE_ID   = new byte[] { 0xE7 };
            public static readonly byte[] SIMPLE_BLOCK_ID       = new byte[] { 0xA3 };


            public long         Position        { get; set; } = 0;
            public int          Timecode        { get; set; } = 0;
            public List<Block>  Blocks          { get; set; } = new List<Block>();
            public VINTElement  SourceElement   { get; set; } // dla debugowania

            public Cluster(VINTElement clusterElement)
            {
                this.SourceElement       = clusterElement;
                this.Position            = clusterElement.IdIndex;
                

                // Timecode
                VINTElement timecodeElement = new VINTElement( CLUSTER_TIMECODE_ID, clusterElement.Data );
                if (timecodeElement.State == StateCode.SUCCESS)  {
                    for( int i= 0; i< timecodeElement.Data.Length; i++ ) 
                            { Timecode = ( Timecode << 8 ) | timecodeElement.Data[i]; }
                }

                // SimpleBlock(s)
                List<VINTElement> blockElements = VINTElement.GetVINTElementList( SIMPLE_BLOCK_ID, clusterElement.Data );
                foreach (var be in blockElements)  {  Blocks.Add( new Block(be) );    }
            }


            public override string ToString()    {   return $"Cluster: Timecode = {Timecode}, Blocks = {Blocks.Count}";   }
    }
}
