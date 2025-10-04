using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.BIT {
    public static partial class Bit {

        /// <summary>  ==================================================================
        ///            language: C#
        ///            time:     Maj 2025
        ///            author:   mainavast@gmail.com
        ///            
        ///            e x a m p l e   o f   u s i n g :   
        ///                       Bit.RESULT bt = Bit.Test( ref vale, 3) 
        ///                       if( bt != Bit.RESULT.ERROR && bt == Bit.RESULT.ON ) {...}  
        ///                       else if( bt != Bit.RESULT.ERROR && bt == Bit.RESULT.OFF ) {...}
        ///                       else if( bt == Bit.RESULT.ERROR ) {...}
        ///                       
        ///            u s i n g   i n   p r a c t i c :
        ///                        private int GetVintMarkerIndex(byte b) {
        ///                             Bit.RESULT result;
        ///                             for(int i = 7; i >= 0; i--) {
        ///                                 result = Bit.Test(b, i);
        ///                                 if(result != Bit.RESULT.ERROR && result == Bit.RESULT.ON)  return i; 
        ///                                 else if(result == Bit.RESULT.ERROR)   return -1;
        ///     
        ///                             }
        ///                             return -1;
        ///                         }
        /// =============================================================================    </summary>


        public enum RESULT {
            ON,
            OFF,
            ERROR
        }

        public static readonly int SIZE_OF_BYTE     = 8;
        public static readonly int SIZE_OF_INT      = 32;
        public static readonly int SIZE_OF_LONG     = 64;


        #region RESULT Test( ref value, int index ) _ 
        public static RESULT Test(byte value, int index) {
            if(index < 0 || index >= SIZE_OF_BYTE) return RESULT.ERROR;
            int mask = 1 << index;
            return (value & mask) == mask ? RESULT.ON : RESULT.OFF;
        }

        public static RESULT Test(int value, int index) {
            if(index < 0 || index >= SIZE_OF_INT) return RESULT.ERROR;
            int mask = 1 << index;
            return (value & mask) == mask ? RESULT.ON : RESULT.OFF;
        }

        public static RESULT Test(long value, int index) {
            if(index < 0 || index >= SIZE_OF_LONG) return RESULT.ERROR;
            long mask = 1L << index;
            return (value & mask) == mask ? RESULT.ON : RESULT.OFF;
        }
        #endregion



        #region RESULT Set( ref value, int index ) _
        public static RESULT Set(ref byte value, int index) {
            if(index < 0 || index >= SIZE_OF_BYTE) return RESULT.ERROR;
            int mask = 1 << index;
            value |= (byte)mask;
            return RESULT.ON;
        }



        public static RESULT Set(ref int value, int index) {
            if(index < 0 || index >= SIZE_OF_INT) return RESULT.ERROR;
            int mask = 1 << index;
            value |= mask;
            return RESULT.ON;
        }

        public static RESULT Set(ref long value, int index) {
            if(index < 0 || index >= SIZE_OF_LONG) return RESULT.ERROR;
            long mask = 1L << index;
            value |= mask;
            return RESULT.ON;
        }
        #endregion



        #region RESULT Reset( ref value, int index ) _ 
        public static RESULT Reset(ref byte value, int index) {
            if(index < 0 || index >= SIZE_OF_BYTE) return RESULT.ERROR;
            int mask = ~(1 << index);
            value &= (byte)mask;
            return RESULT.OFF;
        }

        public static RESULT Reset(ref int value, int index) {
            if(index < 0 || index >= SIZE_OF_INT) return RESULT.ERROR;
            int mask = ~(1 << index);
            value &= mask;
            return RESULT.OFF;
        }

        public static RESULT Reset(ref long value, int index) {
            if(index < 0 || index >= SIZE_OF_LONG) return RESULT.ERROR;
            long mask = ~(1L << index);
            value &= mask;
            return RESULT.OFF;
        } 
        #endregion
    }  
}
