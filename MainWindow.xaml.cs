using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using CodexDir.VINT;



namespace CodexDir
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ProgramData.InitializeProgramData();
        }

        private void ButtonStart_Click(object sender, RoutedEventArgs e) {

            Console.ForegroundColor = ConsoleColor.Green;
            foreach( string dirName in ProgramData.SourceDirNames ) { Console.WriteLine( dirName ); } 
            Console.ResetColor();
        }

        private void ButtonStop_Click(object sender, RoutedEventArgs e) {
            this.Close();
        }

        private void ButtonCommand_Click(object sender, RoutedEventArgs e) {
            this.Close();
        }

        private void ButtonExtend_Click(object sender, RoutedEventArgs e) {
            this.Close();
        }

        private void ButtonInfo_Click(object sender, RoutedEventArgs e) {
            this.Close();
        }
    }
}