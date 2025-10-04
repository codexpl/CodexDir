using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.BIT {
    public static partial class  Bit {

                public static bool  IsPositive( byte value ) {
                    RESULT result = Test( value, SIZE_OF_BYTE - 1 );
                    if( result != RESULT.ERROR && result == RESULT.OFF ) return true;
                    return false;
                }

                public static bool IsNegative( byte value ) {
                    RESULT result = Test( value, SIZE_OF_BYTE - 1 );
                    if( result != RESULT.ERROR && result == RESULT.ON ) return true;
                    return false;
                }

                public static bool IsPositive( int value ) {
                    RESULT result = Test( value, SIZE_OF_INT - 1 );
                    if( result != RESULT.ERROR && result == RESULT.OFF ) return true;
                    return false;
                }

                public static bool IsNegative( int value ) {
                    RESULT result = Test( value, SIZE_OF_INT - 1 );
                    if( result != RESULT.ERROR && result == RESULT.ON ) return true;
                    return false;
                }

                public static bool IsPositive( long value ) {
                    RESULT result = Test( value, SIZE_OF_LONG - 1 );
                    if( result != RESULT.ERROR && result == RESULT.OFF ) return true;
                    return false;
                }

                public static bool IsNegative( long value ) {
                    RESULT result = Test( value, SIZE_OF_LONG - 1 );
                    if( result != RESULT.ERROR && result == RESULT.ON ) return true;
                    return false;
                }
    } 
}
