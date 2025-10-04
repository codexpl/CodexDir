using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodexDir {
    internal static partial class ProgramData {
        public static void InitializeProgramData() {
            if ( ! Directory.Exists( PROGRAM_ROOT_DIRECTORY_PATH ) ) { 
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Nie można odnależć głównego katalogu programu: " + Environment.NewLine +  PROGRAM_ROOT_DIRECTORY_PATH );
                Console.ResetColor();
            }
            string[]  folders = Directory.GetDirectories( PROGRAM_ROOT_DIRECTORY_PATH );
            foreach ( string folder in folders ) { SourceDirNames.Add( folder ); }
        }
    }
}
