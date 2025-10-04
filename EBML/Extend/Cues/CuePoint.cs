using CodexDir.VINT;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CodexDir.EBML.Extend {
public partial class CuePoint:VINTElement {

       /* validacja :
            po wystÄ…pieniu CUE_POINT_ID (0xBB) musi wystÄ…piÄ‡ CUE_TIME_ID (0xB3) w jego danych
            w danych CUE_POINT_ID musi rĂłwnieĹĽ wystÄ…piÄ‡ CUE_TRACK_POSITIONS_ID (0xB7)
            CUE_TRACK_POSITIONS_ID nie wystÄ™puje po CUE_POINT_ID, tylko jako jego subelement
        */





        public CuePoint( VINTElement cueVint ):base( cueVint ) {

             if( cueVint.DataLength > MAX_CUEPOINT_DATA_LENGTH ) return;

            _time            = new VINTElement(CUE_TIME_ID, cueVint.Data);
            if (_time.State < StateCode.ERROR ) { for ( int i = 0; i < _time.Data.Length; i++ ) {  CueTime = ( CueTime << 8 ) | _time.Data[i]; } }
            

            _trackPositions  = new VINTElement(CUE_TRACK_POSITIONS_ID, cueVint.Data);
            if (_trackPositions.State > StateCode.SUCCESS || _trackPositions.Data.Length == 0) { return; }

            _track           = new VINTElement(CUE_TRACK_ID, _trackPositions.Data);
            if (_track.State > StateCode.SUCCESS || _track.Data.Length == 0) { return; }
            for ( int i = 0; i < _track.Data.Length; i++ ) { CueTrack = ( CueTrack << 8 ) | _track.Data[i]; }

            _clusterPos      = new VINTElement(CUE_CLUSTER_POSITION_ID, _trackPositions.Data);
            if (_clusterPos.State > StateCode.SUCCESS || _clusterPos.Data.Length == 0) { return; }
            for ( int i = 0; i < _clusterPos.Data.Length; i++ ) { CueClusterPos = ( CueClusterPos << 8 ) | _clusterPos.Data[i]; }

            State = StateCode.SUCCESS;

        }




        public override string ToString() {
            string s = "";
            if( base.State == StateCode.SUCCESS ) s = base.ToString() + Environment.NewLine;
            if ( State == StateCode.SUCCESS ) { 
                    
                    s += $"\t C u e P o i n t : {Environment.NewLine} " +
                                $" ----------------------------------------------------------------------------------------" + Environment.NewLine +
                                $"\t\t  Time: . . . . . . . {CueTime} {Environment.NewLine} " +
                                $"\t\t  Time Data.Length  . {_time.DataLength} {Environment.NewLine}" +
                                $"\t\t  Track:  . . . . . . {CueTrack} {Environment.NewLine}" +
                                $"\t\t  Track Data.Length . {_track.DataLength} {Environment.NewLine}" +
                                $"\t\t  ClusterPos: . . . . {CueClusterPos} {Environment.NewLine}" +
                                $"\t\t  ClusterPos Data.Length . {_clusterPos.DataLength} {Environment.NewLine}" +
                                $" ----------------------------------------------------------------------------------------" + Environment.NewLine;
            }
            return s;
        }
    }
}
