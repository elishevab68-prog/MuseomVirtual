using MuseumEntities;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;

namespace Client_WPF
{
    public partial class wNewArtifact : Window
    {
        public wNewArtifact()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("יש להזין שם למוצג");
                return;
            }

            int.TryParse(txtCreationYear.Text, out int year);
            decimal.TryParse(txtEstimatedValue.Text, out decimal value);

            Artifact newArtifact = new Artifact
            {
                Id = txtId.Text.Trim(),
                Name = txtName.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                CreationYear = year,
                EstimatedValue = value,
                CategoryId = txtCategoryId.Text.Trim(),
                EraId = txtEraId.Text.Trim(),
                CreatorId = txtCreatorId.Text.Trim(),
                LocationId = txtLocationId.Text.Trim(),
                SecurityStatus = txtSecurityStatus.Text.Trim()
            };

            bool isOK = sendToServer(newArtifact);

            if (isOK)
            {
                MessageBox.Show("המוצג נוסף בהצלחה!");
                DialogResult = true;
            }
        }

        private bool sendToServer(Artifact newArtifact)
        {
            HttpClient _client = new HttpClient();

            try
            {
                newArtifact.Category = null;
                newArtifact.Era = null;
                newArtifact.Creator = null;
                newArtifact.Location = null;

                var response = _client.PostAsJsonAsync("https://localhost:7132/api/Artifacts", newArtifact).Result;

                if (response.IsSuccessStatusCode)
                    return true;

                MessageBox.Show("השרת החזיר שגיאה: " + response.StatusCode);
                return false;
            }
            catch (HttpRequestException)
            {
                MessageBox.Show("שגיאה בתקשורת עם השרת");
                return false;
            }
            catch (Exception)
            {
                MessageBox.Show("שגיאה כלשהי ארעה");
                return false;
            }
        }
    }
}