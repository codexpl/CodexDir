using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.EBML {
   public class EBMLConst {


        public  static readonly     byte[]  EBML_ID                 = new byte[] { 0x1A, 0x45, 0xDF, 0xA3 }; 
        public  static readonly     byte[]  EBML_INFO_ID            = new byte[] { 0x15, 0x49, 0xA9, 0x66 };
        public  static readonly     byte[]  DOC_TYPE_WEBM           = new byte[] { 0x77, 0x65, 0x62, 0x6D }; 
        public  static readonly     byte[]  TRACKS_ID               = new byte[] { 0x16, 0x54, 0xAE, 0x6B };


        // Cues
        public static readonly      byte[] CUES_ID                  = new byte[] { 0x1C, 0x53, 0xBB, 0x6B };
        public static readonly      byte[] CUE_POINT_ID             = new byte[] { 0xBB };
        public static readonly      byte[] CUE_TIME_ID              = new byte[] { 0xB3 };
        public static readonly      byte[] CUE_TRACK_POSITIONS_ID   = new byte[] { 0xB7 };
        public static readonly      byte[] CUE_TRACK_ID             = new byte[] { 0xF7 };
        public static readonly      byte[] CUE_CLUSTER_POS_ID       = new byte[] { 0xF1 };


        // Segment
        public static readonly     byte[] SEGMENT_ID                = new byte[] { 0x18, 0x53, 0x80, 0x67 };
        public static readonly     byte[] SEGMENT_INFO_ID           = new byte[] { 0x15, 0x49, 0xA9, 0x66 };


        // _chapters
        public static readonly     byte[] CHAPTERS_ID               = new byte[] { 0x10, 0x43, 0xA7, 0x70 };
        public static readonly     byte[] EDITION_ENTRY_ID          = new byte[] { 0x45, 0xB9 };
        public static readonly     byte[] CHAPTER_ATOM_ID           = new byte[] { 0xB6 };
        public static readonly     byte[] CHAPTER_TIME_START_ID     = new byte[] { 0x91 };
        public static readonly     byte[] CHAPTER_TIME_END_ID       = new byte[] { 0x92 };
        public static readonly     byte[] CHAPTER_DISPLAY_ID        = new byte[] { 0x80 };
        public static readonly     byte[] CHAPTER_STRING_ID         = new byte[] { 0x85 };
        public static readonly     byte[] CHAPTER_LANGUAGE_ID       = new byte[] { 0x43, 0x7C };
        public static readonly     byte[] CHAPTER_UID_ID            = new byte[] { 0x73, 0xC4 };


        public static readonly     byte[] TAGS_ID                   = new byte[] { 0x12, 0x54, 0xC3, 0x67 };
        public static readonly     byte[] TAG_ID                    = new byte[] { 0x73, 0x73 };
        public static readonly     byte[] SIMPLE_TAG_ID             = new byte[] { 0x67, 0xC8 };
        public static readonly     byte[] TAG_NAME_ID               = new byte[] { 0x45, 0xA3 };
        public static readonly     byte[] TAG_STRING_ID             = new byte[] { 0x44, 0x87 };
        public static readonly     byte[] TAG_LANGUAGE_ID           = new byte[] { 0x44, 0x7A };
        public static readonly     byte[] TAG_TARGETS_ID            = new byte[] { 0x63, 0xC0 };


    }
}
