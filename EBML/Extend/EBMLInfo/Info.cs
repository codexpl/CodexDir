using CodexDir.VINT;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.EBML.Extend {
 public class Info {

            private readonly byte [] ID_TIMECODE_SCALE = new byte[] { 0x2A, 0xD7, 0xB1 }; // ID elementu TimecodeScale
            private readonly byte [] ID_MUXING_APP     = new byte[] { 0x4D, 0x80 };       // ID elementu MuxingApp
            private readonly byte [] ID_WRITING_APP    = new byte[] { 0x57, 0x41 };       // ID elementu WritingApp


            private VINTElement _vintTimecodeScale = null;
            private VINTElement _vintMuxingApp     = null;
            private VINTElement _vintWritingApp    = null;

            public uint         TimecodeScale
            {
                get {
                        if (_vintTimecodeScale == null || _vintTimecodeScale.State > StateCode.SUCCESS || _vintTimecodeScale.DataLength == 0)  return 0xFFFFFFFF;
                        uint value = 0;
                        for (int i = 0; i < _vintTimecodeScale.DataLength; i++)
                        {
                            value <<= 8;
                            value |= _vintTimecodeScale.Data[i];
                        }
                        return value;
                }
            }

            public string       MuxingApp
            {
                get
                {
                    if (_vintMuxingApp == null || _vintMuxingApp.State > StateCode.SUCCESS)  return "";
                    return Encoding.UTF8.GetString(_vintMuxingApp.Data);
                }
            }

            public string       WritingApp
            {
                get
                {
                    if (_vintWritingApp == null || _vintWritingApp.State > StateCode.SUCCESS ) return "";
                    return Encoding.UTF8.GetString(_vintWritingApp.Data);
                }
            }

            public override string ToString()
            {
                return $"TimecodeScale: . . . . . . . {TimecodeScale}\n" +
                       $"MuxingApp: . . . . . . . . . {MuxingApp}\n" +
                       $"WritingApp:  . . . . . . . . {WritingApp}\n";
            }


            public Info( byte[] bytesData ) {
                _vintTimecodeScale = new VINTElement( ID_TIMECODE_SCALE, bytesData );
                _vintMuxingApp     = new VINTElement( ID_MUXING_APP, bytesData );
                _vintWritingApp    = new VINTElement( ID_WRITING_APP, bytesData );
            }

    }
}
