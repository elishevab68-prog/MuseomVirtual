using System.Windows;

namespace Client_WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            wNewArtifact wNew = new wNewArtifact();
            wNew.ShowDialog();
        }

        private void loadAllArtifacts(object sender, RoutedEventArgs e)
        {
            wAllArtifacts wAll = new wAllArtifacts();
            wAll.ShowDialog();
        }
    }
}