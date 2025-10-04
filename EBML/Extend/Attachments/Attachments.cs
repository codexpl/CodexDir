using CodexDir.VINT;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.EBML.Extend {
    // https://www.matroska.org/technical/specs/index.html    
    // when State = WARNING         - oznacza to, ĹĽe nie znaleziono sekcji attachments w danych segmentu
    //              NOT_EXIST   - oznacza to, ĹĽe nie znaleziono ĹĽadnych zaĹ‚Ä…cznikĂłw w sekcji attachments
    public partial class Attachments {

        public static readonly     byte[] ATTACHMENTS_ID            = new byte[] { 0x19, 0x41, 0xA4, 0x69 };
        public static readonly     byte[] ATTACHED_FILE_ID         = new byte[] { 0x61, 0xA7 };
        public static readonly     byte[] FILE_NAME_ID             = new byte[] { 0x66, 0xE5 };
        public static readonly     byte[] FILE_MIME_TYPE_ID        = new byte[] { 0x66, 0x60 };
        public static readonly     byte[] FILE_DATA_ID             = new byte[] { 0x65, 0xC0 };
        public static readonly     byte[] FILE_UID_ID              = new byte[] { 0x46, 0xAE }; // opcjonalne

        
        public StateCode State { get; private set; } = StateCode.INIT;
        public List<VINTElement> AttachedFiles { get; set; } = new List<VINTElement>();

        public Attachments( byte[] segmentData ) {
            VINTElement attachments = new VINTElement( ATTACHMENTS_ID, segmentData );
            if( attachments.State > StateCode.SUCCESS ) { this.State = StateCode.WARNING; return; }
            AttachedFiles = VINTElement.GetVINTElementList( ATTACHED_FILE_ID, segmentData );
            if( AttachedFiles.Count < 1 ) { this.State = StateCode.ERROR; return; }
            State = StateCode.SUCCESS;  
        }

        public Attachments() {
            this.State = StateCode.INIT;
            this.AttachedFiles = new List<VINTElement>();
        }
    }
}
