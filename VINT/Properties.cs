using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.VINT {
    public enum StateCode { SUCCESS, WARNING, ERROR, INIT }
    public partial class VINTElement {

        public  StateCode   State                       { get; private set; } = StateCode.INIT;
        public  byte[]      Id                          { get; private set; } = null;        // sygnatura obiektu VINTElement. zapisana w publicznym polu do identywikacji łatwej gdy jest wiele obiektów VINTElement w użyciu.
        public  int         IdIndex                     { get; private set; } = 0;           // index wystapienia sygnatury w pliku źródłowym.  -1 jeżeli nie występuje.
        public  int         VintWidth                   { get; private set; } = 0;           // rozmiar pola VINT w bajtach
        public  int         DataIndex                   { get; private set; } = 0;           // index początku danych w tablicy źródłowej 
        public  long        DataLength                  { get; private set; } = 0;           // długość danych w bajtach. jeżeli this.Data = null =  0
        public  byte[]      Data                        { get; private set; } = null;
        public  byte[]      Source                      { get; private set; } = null;
        public  int         LastIndexInSource           { get; private set; } = 0;
        public  int         RestBytesInSource           { get; private set; } = 0;

        } 
}
