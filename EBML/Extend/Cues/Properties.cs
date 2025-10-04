using CodexDir.VINT;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.EBML.Extend {
 public partial class CuePoint:VINTElement {
        public const           int    MAX_CUEPOINT_DATA_LENGTH  = 128;
        public static readonly byte[] CUE_POINT_ID              = new byte[] { 0xBB };
        public static readonly byte[] CUE_TIME_ID               = new byte[] { 0xB3 };
        public static readonly byte[] CUE_TRACK_POSITIONS_ID    = new byte[] { 0xB7 };
        public static readonly byte[] CUE_TRACK_ID              = new byte[] { 0xF7 };
        public static readonly byte[] CUE_CLUSTER_POSITION_ID   = new byte[] { 0xF1 };


        public      StateCode    State               { get; set; } = StateCode.INIT;
        private     VINTElement  _time              = null;
        private     VINTElement  _trackPositions    = null;
        private     VINTElement  _track             = null;
        private     VINTElement  _clusterPos        = null;

        public      int          CueTime             { get; set; } = 0;
        public      int          CueTrack            { get; set; } = 0;
        public      int          CueClusterPos       { get; set; } = 0;

    }
}
