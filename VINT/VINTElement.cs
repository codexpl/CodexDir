using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CodexDir.BIT;

namespace CodexDir.VINT {
    
    public partial class VINTElement {
   

            public int TotalLength() => this.Id.Length + this.VintWidth + (int) this.DataLength;

            public VINTElement(  byte[] vintId, byte[] src ) {    

                    this.Id                 =   vintId;
                    this.Source             =   src;

                    if( vintId == null || vintId.Length < 1 ||  src == null ) return;
                    if( src.Length < vintId.Length + 2 ) return; 


                    this.IdIndex            =   VINTUtils.GetIdIndexInSrc( vintId, src );
                    if( this.IdIndex ==  -1) return; 
                    if( src.Length <  this.IdIndex + vintId.Length + 2 )  return; 


                    byte vintByte = src[ this.IdIndex + vintId.Length ];
                    if( vintByte == 0x00 || vintByte == 0xFF ) return; 


                    this.VintWidth   =  VINTUtils.GetVintWidth( vintByte );
                    this.DataIndex   =  this.IdIndex + this.Id.Length + this.VintWidth;
                    if( src.Length  <=  this.DataIndex ) return; 


                    this.DataLength = (int) VINTUtils.GetVintValue( vintId, src );
                    if ( Bit.IsNegative( this.DataLength) ) return; 

                    int availableDataLength = src.Length - this.DataIndex;
                    this.RestBytesInSource = Source.Length - DataIndex - (int) DataLength;
                    if( src.Length < this.DataIndex + this.DataLength  ) { 
                            this.Data = new byte[ availableDataLength ];
                            Array.Copy( src, this.DataIndex, this.Data, 0, availableDataLength );
                            State = StateCode.WARNING; return; 
                    }

                    this.Data = new byte[ this.DataLength ];
                    Array.Copy( src, this.DataIndex, this.Data, 0, this.DataLength );
                    this.State = StateCode.SUCCESS; return;
            }



            //  K o p y    c o n s t r u c t o r
            public VINTElement( VINTElement other ) {
                    if( other == null ) return;
                    this.Id                 =   other.Id;
                    this.IdIndex            =   other.IdIndex;
                    this.VintWidth          =   other.VintWidth;
                    this.DataIndex          =   other.DataIndex;
                    this.DataLength         =   other.DataLength;
                    this.Data               =   other.Data;
                    this.Source             =   other.Source;
                    this.LastIndexInSource  =   other.LastIndexInSource;
                    this.RestBytesInSource  =   other.RestBytesInSource;
                    this.State              =   other.State;
            }


            //  E m p t y    o b j e c t
            public VINTElement() {
                this.State              =   StateCode.INIT;
                this.Id                 =   new byte[ 0 ];
                this.IdIndex            =   0; 
                this.VintWidth          =   0;
                this.DataIndex          =   0;
                this.DataLength         =   0;
                this.Data               =   new byte[ 0 ];
                this.Source             =   new byte[ 0 ];
                this.LastIndexInSource  =   0;
                this.RestBytesInSource  =   0;
            }
        }  
}
