using CodexDir.VINT;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.EBML.Extend {
    public class Block {
            public  int             TrackNumber         { get; set; }
            public  short           TimecodeOffset      { get; set; }
            public  byte            Flags               { get; set; }
            public  byte[]          Payload             { get; set; }
            public  VINTElement     SourceElement       { get; set; }

            public Block(VINTElement blockElement)
            {
                    SourceElement       = blockElement;
                    var data      = blockElement.Data.ToArray();

                    if (data.Length < 4) return; // minimalna dĹ‚ugoĹ›Ä‡

                    TrackNumber     = data[0]; // zakĹ‚adamy 1 bajtowy VINT
                    TimecodeOffset  = BitConverter.ToInt16(data, 1);
                    Flags           = data[3];
                    Payload         = data.Skip(4).ToArray();
            }

            public override string ToString()  {
                return $"Block: Track={TrackNumber}, TimecodeOffset={TimecodeOffset}, Flags=0x{Flags:X2}, Payload={Payload.Length} bytes";
            }

    }                                  
}
