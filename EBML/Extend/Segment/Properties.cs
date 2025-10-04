using CodexDir.VINT;

using FFMpegCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.EBML.Extend {
 public partial class Segment:VINTElement {


        public   ResultFlags             Flags           {  get; set; } = 0;

        private   Info                   _info;
        public    Info                   Info { get { if (Flags.HasFlag(ResultFlags.INFO )) return _info;  else return new Info( new byte[0]); }  }     

        private   List<TrackEntry>       _trackEntries    = new List<TrackEntry>();
        public    List<TrackEntry>       TrackEntries { get { if( Flags.HasFlag(ResultFlags.TRACKS)) return _trackEntries; else return new List<TrackEntry>(); } }

        private   List<Cluster>          _clusters        = new List<Cluster>();
        public    List<Cluster>          Clusters     { get { if( Flags.HasFlag( ResultFlags.CLUSTER)) return _clusters; else return new List<Cluster>(); } }

        private   List<TimeLineEntry>    _timeLine        = new List<TimeLineEntry>();
        public    List<TimeLineEntry>    TimeLine     { get { if (Flags.HasFlag( ResultFlags.CLUSTER)) return _timeLine; else return new List<TimeLineEntry>(); } }

        private   List<CuePoint>         _cuePointers     = new List<CuePoint>();
        public    List<CuePoint>         CuePointers  { get { if ( Flags.HasFlag( ResultFlags.CUES)) return _cuePointers; else return new List<CuePoint>(); } }

        private   Attachments            _attachments     = new Attachments();
        public    Attachments            Attachments  { get { if ( Flags.HasFlag( ResultFlags.ATTACHMENTS)) return  _attachments; else return new Attachments( new byte[0]); } }

        private   Chapters               _chapters;
        public    Chapters               Chapters     { get { if( Flags.HasFlag(ResultFlags.CHAPTERS)) return _chapters; else return new Chapters( new byte[0]); } }

        private   Tags                   _tags;
        public    Tags                   Tags         { get { if ( Flags.HasFlag( ResultFlags.TAGS)) return _tags; else return new Tags( new byte[0]); } }

    } 
}
