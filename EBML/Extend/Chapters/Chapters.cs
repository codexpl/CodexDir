using CodexDir.VINT;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.EBML.Extend {
    public partial class Chapters {

       public StateCode State { get; private set; } = StateCode.INIT;


        public Chapters( byte[] segmentData ) {
            VINTElement chapters = new VINTElement( EBMLConst.CHAPTERS_ID, segmentData );
            if( chapters.State > StateCode.WARNING ) { this.State = StateCode.ERROR; return; }
            this.State = StateCode.SUCCESS;
        }

        
    }
}
