using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir.VINT {
    public partial class VINTElement {



        public static List<VINTElement> GetVINTElementList(byte[] id, byte[] data)
        {
            List<int>           indexes     = GetVintSignatureList(id, data);
            List<VINTElement>   elements    = new List<VINTElement>();
            byte[]              buffer;
            foreach( int index in indexes)
            {
                buffer = data.Skip(index).ToArray();
                VINTElement element = new VINTElement(id, buffer );
                if (element.State < StateCode.ERROR)
                {
                    element.Source = data;
                    element.IdIndex += index;
                    element.DataIndex += index;
                    element.LastIndexInSource = data.Length - 1;
                    elements.Add(element);
                }
            }  
            return elements;
        }



        private static List<int> GetVintSignatureList(byte[] id, byte[] data)
        {
            List<int> indexes = new List<int>();
            int index = 0;
            while (index < data.Length)
            {
                if (data.Skip(index).Take(id.Length).SequenceEqual(id))
                {
                    indexes.Add(index);
                    index += id.Length;
                }
                else  { index++; }
            }
            return indexes;
        }



    }  
}
