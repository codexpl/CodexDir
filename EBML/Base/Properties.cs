using CodexDir.EBML.Extend;
using CodexDir.VINT;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.EBML.Base {
    public partial class EBMLElement {


        private       VINTElement         _vintSegment;
        public        Segment             Segment                         {  get; private set; }
        public        StateCode           State                           {  get; private set; }    
        public        EbmlHeader          Header                          {  get; private set; }
    }  
}
