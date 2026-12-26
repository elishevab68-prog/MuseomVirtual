using MuseumEntities;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;

namespace Client_WPF
{
    public partial class wAllArtifacts : Window
    {
        public wAllArtifacts()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            HttpClient _client = new HttpClient();

            try
            {
                var response = _client.GetFromJsonAsync<List<Artifact>>("https://localhost:7132/api/Artifacts").Result;

                if (response != null)
                    dgArtifacts.ItemsSource = response;
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show("שגיאה חזרה מהשרת");
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה כלשהי ארעה");
            }
        }
    }
}