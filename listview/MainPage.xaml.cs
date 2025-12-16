using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
namespace listview
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<Foto> dane { get; set; } = new ObservableCollection<Foto>();

        public ObservableCollection<Foto> daneJson { get; set; } = new ObservableCollection<Foto>();
        public MainPage()
        {       
            InitializeComponent();
            
            lista.BindingContext = daneJson;
            lista.ItemsSource = daneJson;

            //Dane("dane.txt");
            Dane2("dane.json");
            WriteLineAsync("test.txt", "kurwa działaj");
        }


        private async Task WriteLineAsync(string fileName, string text)
        {
            string dir = FileSystem.AppDataDirectory;
            string path = Path.Combine(dir, "test.txt");
            using StreamWriter writer = new StreamWriter(path, append: true);
            writer.Write('Q');
            dir = FileSystem.AppDataDirectory;

            StreamReader reader = new StreamReader(path);
            string content = await reader.ReadToEndAsync();
            var tmp = "skdofh ";
            // DEBUG: confirm write
        }

        public async void Dane(string nazwa)
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync(nazwa);
            using var reader = new StreamReader(stream);

            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                var parts = line.Split(',');
                dane.Add(new Foto(parts[0], parts[1]));
            }
        }
        public async void Dane2(string nazwa)
        {
            
            ObservableCollection<Foto> json = JsonSerializer.Deserialize<ObservableCollection<Foto>>(await FileSystem.OpenAppPackageFileAsync(nazwa));
            foreach(var image in json)
            {
                daneJson.Add(image);
            }
        }
    }
}
