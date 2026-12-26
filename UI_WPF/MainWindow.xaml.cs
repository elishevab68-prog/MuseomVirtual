using BL;
using DAL;
using System.Windows;

namespace UI_WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            dgAllArtifacts.ItemsSource = new ArtifactBL(new ArtifactDAL()).GetAll();
        }
    }
}