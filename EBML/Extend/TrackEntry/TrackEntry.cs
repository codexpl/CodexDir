using CodexDir.VINT;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.EBML.Extend {
 public class TrackEntry
    {

        public static readonly byte[] TRACK_NUMBER_ID       = new byte[]  { 0xD7 };
        public static readonly byte[] TRACK_TYPE_ID         = new byte[]  { 0x83 };
        public static readonly byte[] TRACK_UID             = new byte[]  { 0x73, 0xC5 };
        public static readonly byte[] CODEC_ID              = new byte[]  { 0x86 };
        public static readonly byte[] CODEC_PRIVATE_ID      = new byte[]  { 0x63, 0xA2 };


        public int          TrackNumber         { get; set; }
        public int          TrackType           { get; set; }
        public int          TrackUID            { get; set; }
        public string       CodecID             { get; set; } = "";
        public byte[]       CodecPrivate        { get; set; } = new byte[0];
        public VINTElement  SourceElement       { get; set; } // dla debugowania





        public TrackEntry( VINTElement trackEntry ) {
            
            SourceElement = trackEntry;
            // Przeszukujemy wnÄ™trze TrackEntry
            byte[] trackData = trackEntry.Data.ToArray();

            // Szukamy pod-elementĂłw
            VINTElement trackNumberElement   = new VINTElement(TRACK_NUMBER_ID, trackData);
            VINTElement trackTypeElement     = new VINTElement(TRACK_TYPE_ID, trackData);
            VINTElement trackUIDElement      = new VINTElement(TRACK_UID, trackData);
            VINTElement codecIdElement       = new VINTElement(CODEC_ID, trackData);
            VINTElement codecPrivateElement  = new VINTElement(CODEC_PRIVATE_ID, trackData);


            TrackNumber = trackNumberElement.Data.Length > 0 ? trackNumberElement.Data[0] : 0;
            TrackType = trackTypeElement.Data.Length > 0 ? trackTypeElement.Data[0] : 0;
            CodecID = System.Text.Encoding.UTF8.GetString(codecIdElement.Data);
            CodecPrivate = codecPrivateElement.Data.ToArray();

            byte[] uidBytes = trackUIDElement.Data.ToArray();

            switch (uidBytes.Length)
                 {
                    case 1:
                            TrackUID = uidBytes[0];
                            break;
                    case 2:
                            TrackUID = BitConverter.ToUInt16(uidBytes, 0);
                            break;
                    case 4:
                            TrackUID = (int) BitConverter.ToUInt32(uidBytes, 0);
                            break;
                    case 8:
                            TrackUID = (int) BitConverter.ToUInt64(uidBytes, 0);
                            break;
                    default:
                            // RÄ™czne skĹ‚adanie bajtĂłw dla nietypowych dĹ‚ugoĹ›ci
                            TrackUID = 0;
                            for (int i = 0; i < uidBytes.Length; i++)
                            {
                                TrackUID <<= 8;
                                TrackUID |= uidBytes[i];
                            }
                            break;
                    }
        }



        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"TrackEntry:");
            sb.AppendLine($"  TrackNumber: . . . . .  {TrackNumber}");
            sb.AppendLine($"  TrackType: . . . . . .  {TrackType} ({(TrackType == 1 ? "video" : TrackType == 2 ? "audio" : "other")})");
            sb.AppendLine($"  TrackUID: . . . . . . . {TrackUID}");
            sb.AppendLine($"  CodecID: . . . . . . .  {CodecID}");
            sb.AppendLine($"  CodecPrivate:. . . . .  {(CodecPrivate.Length > 0 ? BitConverter.ToString(CodecPrivate).Replace("-", " ") : "(none)")}");
            return sb.ToString();
        }
    } 
}
