using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CodexDir.BIT;

namespace CodexDir.VINT {
    public static class VINTUtils
    {

        public const int MIN_VINT_WIDTH = 1;
        public const int MAX_VINT_WIDTH = 8;


            public static int GetIdIndexInSrc( byte[] vintId, byte[] src ) {
                ReadOnlySpan<byte> idSpan = new ReadOnlySpan<byte>( vintId);
                ReadOnlySpan<byte> srcSpan = new ReadOnlySpan<byte>(src);
                return srcSpan.IndexOf( idSpan );
            }

            public static int GetVintMarkerIndex( byte b ) {
                Bit.RESULT result;
                for(int i = 7; i >= 0; i--) {
                       result = Bit.Test( b, i);
                       if(result != Bit.RESULT.ERROR && result == Bit.RESULT.ON)  return i; 
                       else if(result == Bit.RESULT.ERROR)   return -1;
                }
                return -1;
            }

            public static long GetVintValue( byte[] vintId, byte[] src ) {
                long vintValue = -1;
                int  idIndex = GetIdIndexInSrc( vintId, src );
                int  vintIndex = idIndex + vintId.Length;
                byte b = src[ vintIndex ];
                int  vintMarkerIndex = GetVintMarkerIndex( b );
                int  vintWidth = 8 - vintMarkerIndex;
                Bit.Reset( ref b, vintMarkerIndex );
                vintValue = (long ) b;
                for (int i = 1; i < vintWidth; i++) {
                    vintValue = (vintValue << 8) | src[vintIndex + i];
                }
                return vintValue;
            }

            public static int GetVintWidth( byte b ) {
                int vintMarkerIndex = GetVintMarkerIndex( b );
                if( vintMarkerIndex == -1 || vintMarkerIndex > 7 ) return -1;
                return 8 - vintMarkerIndex;
            }
    } 
}
