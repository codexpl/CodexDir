using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.EBML.Extend {
        

    [Flags]
    public enum ResultFlags {
        BASE                    = 0b0000_0000_0000_0000,
        INFO                    = 0b0000_0000_0000_0001,
        TRACKS                  = 0b0000_0000_0000_0010,
        CLUSTER                 = 0b0000_0000_0000_0100,
        CUES                    = 0b0000_0000_0000_1000,
        ATTACHMENTS             = 0b0000_0000_0001_0000,
        CHAPTERS                = 0b0000_0000_0010_0000,
        TAGS                    = 0b0000_0000_0100_0000,
        INCOMPLETTE_SEGMENT     = 0b0000_0000_1000_0000
    }
}
