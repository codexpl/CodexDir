using CodexDir.VINT;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.EBML.Extend {
    public partial class Tags {

      public StateCode State { get; private set; } = StateCode.INIT;
        public Tags( byte[] segmentData ) {
            VINTElement tags = new VINTElement( EBMLConst.TAGS_ID, segmentData );
            if( tags.State > StateCode.WARNING ) { this.State = StateCode.ERROR; return; }
            this.State = StateCode.SUCCESS;
        }
    }  
}
