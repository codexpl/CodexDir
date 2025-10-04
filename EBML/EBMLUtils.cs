using CodexDir.VINT;

using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CodexDir.EBML.Extend;

namespace CodexDir.EBML.EBMLElement {
  public static class  EBMLUtils {



        //  EBML Header Validation .
        public static bool HasEbmlHead( byte[] src ) {
            VINTElement     Element     =   new VINTElement( EBMLConst.EBML_ID, src );
            if( Element.State > StateCode.SUCCESS ) return false;
            EbmlHeader      Header  = new EbmlHeader( Element.Data );
            if( Header.State > StateCode.SUCCESS ) return false;

            int    expectetIndexOfSegmentSignature = Element.DataIndex + (int) Element.DataLength;
            VINTElement  vintSegment  = new VINTElement( EBMLConst.SEGMENT_ID, src );
            if( vintSegment.State > StateCode.WARNING ) return false;
            if( expectetIndexOfSegmentSignature != vintSegment.IdIndex ) return false;
            return true;
        }


        public static bool HasCluster( byte[] src ) {
            ReadOnlySpan<byte> buffer = new ReadOnlySpan<byte>( src );
            ReadOnlySpan<byte> cluster = new ReadOnlySpan<byte> ( Cluster.CLUSTER_ID );
            int indexOfCluster = buffer.IndexOf( cluster );
            if( indexOfCluster < 0 ) return false;
            return true;
        }

    }
}
