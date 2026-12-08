using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace szabo_DartsWPF
{
    public class Player
    {
        public int id {  get; set; }
        public string name { get; set; }
        public string birth_date { get; set; }
        public int world_ch_won { get; set; }
        public string profile_url { get; set; }
        public string image_url { get; set; }

        public Player(int id, string name, string birth_date, int world_ch_won, string profile_url, string image_url)
        {
            this.id = id;
            this.name = name;
            this.birth_date = birth_date;
            this.world_ch_won = world_ch_won;
            this.profile_url = profile_url;
            this.image_url = image_url;
        }
    }
    public partial class MainWindow : Window
    {
        private string url = "https://darts.sulla.hu/darts";
        private HttpClient client = new HttpClient();
        List<Player> jatekosok;
        public MainWindow()
        {
            InitializeComponent();
            LoadPlayers();
        }

        public async Task LoadPlayers()
        {
            try
            {
                jatekosok = await client.GetFromJsonAsync<List<Player>>(url);
                dataGrid.ItemsSource = null;
                dataGrid.ItemsSource = jatekosok;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void kivalasztas(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is Player player)
            {
                nev.Content = player.name;
                gyozelmek.Text = player.world_ch_won.ToString();

                if (!string.IsNullOrEmpty(player.image_url))
                {
                    kep.Source = new BitmapImage(new Uri(player.image_url));
                }
                else
                {
                    kep.Source = null;
                }
            }
        }

        private async void hozzaadas(object sender, RoutedEventArgs e)
        {
            try 
            {
                Player player = new Player(-1, "Szabó Levenete Balázs", "2007-05-08", 100, "https://hu.wikipedia.org/wiki/G%C3%A1sp%C3%A1r_Laci", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSO4k6qBEOtCHG76fEj-LSD-TusYkMYhYpjVLJM4OpyLU8lxLvsRKtLD_w&s=10");
                var t = await client.PostAsJsonAsync(url, player);
                LoadPlayers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}");
            }
        }

        private async void torles(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Player)
            {
                try
                {
                    Player player = dataGrid.SelectedItem as Player;
                    var t = await client.DeleteAsync(url + $"/{player.id}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private async void modositas(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is not Player kivalasztott)
            {
                MessageBox.Show("Nincs kiválasztva a játékos!");
                return;
            }

            if (!int.TryParse(gyozelmek.Text, out int ujGyozelmek) || ujGyozelmek < 0)
            {
                MessageBox.Show("Érvényes, nem negatív egész számot adj meg!");
                return;
            }

            try
            {
                Player modositott = new Player(
                    kivalasztott.id,
                    kivalasztott.name,
                    kivalasztott.birth_date,
                    ujGyozelmek,
                    kivalasztott.profile_url,
                    kivalasztott.image_url
                );

                var response = await client.PutAsJsonAsync(url + $"/{kivalasztott.id}",modositott);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Sikeres módosítás!");

                    await LoadPlayers();
                }
                else
                {
                    MessageBox.Show("Sikertelen módosítás! HTTP-kód: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}