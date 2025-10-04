using CodexDir.EBML.Extend;
using CodexDir.VINT;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.EBML.Base {
 public partial  class EBMLElement {

        //     ToDo:
        //      - dodaÄ‡ acceptacje  dla plikĂłw  innych niĹĽ webm.
        public EBMLElement( byte[] bytesData ) {
            VINTElement     Element;
            int             expectetIndexOfSegmentSignature;
            Element = new VINTElement( EBMLConst.EBML_ID, bytesData );
            if( Element.State > StateCode.SUCCESS ) {  this.State = StateCode.ERROR; return; }
            Header = new EbmlHeader( Element.Data );
            if( Header.State > StateCode.SUCCESS ) {  this.State = StateCode.ERROR; return; }

            //  ------------   E b m l   V a l i d a t i o n   s t a r t e d     -----------------
            expectetIndexOfSegmentSignature = Element.DataIndex + (int) Element.DataLength;
            _vintSegment = new VINTElement( EBMLConst.SEGMENT_ID, bytesData );
            if( _vintSegment.State > StateCode.WARNING ) {  this.State = StateCode.ERROR; return; }
            if( expectetIndexOfSegmentSignature != _vintSegment.IdIndex ) { this.State = StateCode.ERROR; return; }
            //  ------------   E b m l   V a l i d a t i o n   f i n i s h e d   -----------------
            this.State = StateCode.SUCCESS;

            Segment = new Segment( _vintSegment );     
        }










        public static List<VINTElement> FindTrackEntries(byte[] tracksData)
        {
            List<VINTElement> trackEntries = new List<VINTElement>();
            byte[] trackEntryId = new byte[] { 0xAE };

            int offset = 0;
            while (offset < tracksData.Length)
            {
                // Szukamy ID TrackEntry od bieĹĽÄ…cego offsetu
                int index = IndexOf(tracksData, trackEntryId, offset);
                if (index == -1) break;

                // Tworzymy VINTElement od znalezionego indeksu
                byte[] slice = tracksData.Skip(index).ToArray();
                VINTElement ve = new VINTElement(trackEntryId, slice);

                // Przesuwamy offset dalej, niezaleĹĽnie od stanu
                offset = index + 1;

                // Dodajemy tylko jeĹ›li element jest funkcjonalny
                if (ve.State != StateCode.ERROR)
                {
                    trackEntries.Add(ve);
                    offset = index + trackEntryId.Length + ve.VintWidth + (int)ve.DataLength;
                }
            }
            return trackEntries;
        }

        private static int IndexOf(byte[] buffer, byte[] pattern, int start)
        {
            for (int i = start; i <= buffer.Length - pattern.Length; i++)
            {
                bool match = true;
                for (int j = 0; j < pattern.Length; j++)
                {
                    if (buffer[i + j] != pattern[j])
                    {
                        match = false;
                        break;
                    }
                }
                if (match) return i;
            }
            return -1;
        }


    } 
}
