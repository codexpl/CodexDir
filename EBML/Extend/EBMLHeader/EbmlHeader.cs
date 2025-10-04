using CodexDir.VINT;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.EBML.Extend {
public partial class EbmlHeader
    {
        public  StateCode        State              { get; private set; } = StateCode.SUCCESS;
        private VINTElement      _version;
        private VINTElement      _readVersion;
        private VINTElement      _maxIdLength;
        private VINTElement      _maxSizeLength;
        private VINTElement      _docType;
        private VINTElement      _docTypeVersion;
        private VINTElement      _docTypeReadVersion;


        public int      Version             { get { return ( _version.State == StateCode.SUCCESS )  ? (int)_version.Data[0]  : -1; } }
        public int      ReadVersion         { get { return ( _readVersion.State == StateCode.SUCCESS )  ? (int)_readVersion.Data[0]  : -1; } }
        public int      MaxIdLength         { get { return ( _maxIdLength.State == StateCode.SUCCESS )  ? (int)_maxIdLength.Data[0]  : -1; } }
        public int      MaxSizeLength       { get { return ( _maxSizeLength.State == StateCode.SUCCESS )  ? (int)_maxSizeLength.Data[0]  : -1; } }
        public string   DocType             { get { return ( _docType.State == StateCode.SUCCESS )  ? Encoding.ASCII.GetString( _docType.Data.ToArray() )  : string.Empty; } }
        public int      DocTypeVersion      { get { return ( _docTypeVersion.State == StateCode.SUCCESS )  ? (int)_docTypeVersion.Data[0]  : -1; } }
        public int      DocTypeReadVersion  { get { return ( _docTypeReadVersion.State == StateCode.SUCCESS )  ? (int)_docTypeReadVersion.Data[0]  : -1; } }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("EBML Header:");
            sb.AppendLine($"  Version: . . . . . . . . . {Version}");
            sb.AppendLine($"  Read Version:  . . . . . . {ReadVersion}");
            sb.AppendLine($"  Max ID Length: . . . . . . {MaxIdLength}");
            sb.AppendLine($"  Max Size Length: . . . . . {MaxSizeLength}");
            sb.AppendLine($"  Doc Type:  . . . . . . . . {DocType}");
            sb.AppendLine($"  Doc Type Version:  . . . . {DocTypeVersion}");
            sb.AppendLine($"  Doc Type Read Version: . . {DocTypeReadVersion}");
            return sb.ToString();
        }

        public EbmlHeader (byte[] data)
        {
            _version             = new VINTElement( new byte[] { 0x42, 0x86 }, data );
            _readVersion         = new VINTElement( new byte[] { 0x42, 0xF7 }, data );
            _maxIdLength         = new VINTElement( new byte[] { 0x42, 0xF2 }, data );
            _maxSizeLength       = new VINTElement( new byte[] { 0x42, 0xF3 }, data );
            _docType             = new VINTElement( new byte[] { 0x42, 0x82 }, data );
            _docTypeVersion      = new VINTElement( new byte[] { 0x42, 0x87 }, data );
            _docTypeReadVersion  = new VINTElement( new byte[] { 0x42, 0x85 }, data );
            if( _docType.State > StateCode.SUCCESS ) {  this.State = StateCode.ERROR; return; }
            this.State = StateCode.SUCCESS;
        }

    } 
}
