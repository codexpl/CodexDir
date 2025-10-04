using CodexDir.VINT;

using FFMpegCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.EBML.Extend {
 public partial class Segment:VINTElement {




        public Segment( VINTElement vintSegment ):base( (VINTElement) vintSegment ) {
            this.Flags = ResultFlags.BASE;
            VINTElement element;
            if( this.State == StateCode.WARNING )  this.Flags |= ResultFlags.INCOMPLETTE_SEGMENT;


            // _info
            element = new VINTElement( EBMLConst.EBML_INFO_ID, this.Data );
            if( element.State == StateCode.SUCCESS )   { 
                    this.Flags |=  ResultFlags.INFO; 
                    this._info = new Info( element.Data );
            }


            // Tracks
            element = new VINTElement( EBMLConst.TRACKS_ID, this.Data );
            if( element.State == StateCode.SUCCESS )   { 
                    List<VINTElement> tEntries = FindTrackEntries( element.Data );
                    if( tEntries != null && tEntries.Count > 0 ) {
                        this.Flags |= ResultFlags.TRACKS;
                        foreach( var tEntry in tEntries ) {
                            TrackEntry te = new TrackEntry( tEntry );
                            if( te.TrackNumber > 0 ) this._trackEntries.Add( te );
                        }
                    }
            }


            // _clusters - tworzenie listy klastrĂłw i linii czasu
            List<VINTElement> vintClusterElements = VINTElement.GetVINTElementList( Cluster.CLUSTER_ID, this.Data );
            if( vintClusterElements.Count > 0 ) { 
                    this.Flags |=  ResultFlags.CLUSTER; 
                    foreach( VINTElement ve in vintClusterElements ) {
                        Cluster cl = new Cluster( ve );
                        if( cl.Blocks.Count > 0 ) this._clusters.Add( cl );
                    }
            }
            this._clusters = this._clusters.OrderBy( c => c.Timecode ).ToList();
            this._timeLine = TimeLineEntry.GetTimeline( this._clusters );


            // CuePoints
            element = new VINTElement( EBMLConst.CUES_ID, this.Data );
            if( element.State == StateCode.SUCCESS )   { 
                    List<VINTElement> cuePointElements = VINTElement.GetVINTElementList( CuePoint.CUE_POINT_ID, element.Data );
                    if( cuePointElements.Count > 0 ) {
                        this.Flags  |=  ResultFlags.CUES;
                        foreach ( VINTElement ve in cuePointElements ) {
                            CuePoint cp = new CuePoint( ve );
                            this._cuePointers.Add( cp );
                        }
                    }
            }


            // _attachments
            this._attachments = new Attachments( this.Data );
            if( this._attachments.State == StateCode.SUCCESS )   { this.Flags |= ResultFlags.ATTACHMENTS; }

            // _chapters
            this._chapters = new Chapters( this.Data );
            if( this._chapters.State == StateCode.SUCCESS )   { this.Flags |=  ResultFlags.CHAPTERS; }

            // _tags
            this._tags = new Tags( this.Data );
            if( this._tags.State == StateCode.SUCCESS )   { this.Flags  |=  ResultFlags.TAGS; }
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


        public int GetMissingBytes() => (int)( this.RestBytesInSource );

    }
}
