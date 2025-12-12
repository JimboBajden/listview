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
        }
        public async void Dane(string nazwa)
        {
            using var resourceStream = await FileSystem.OpenAppPackageFileAsync(nazwa);
            string path="";
            if (resourceStream is FileStream)
            {
                path = (resourceStream as FileStream).Name;
            }
             StreamReader reader = new StreamReader(path);
              string tmp = reader.ReadLine();
             while ( tmp != null)
            {
                string[] tmp2 = tmp.Split(',');
                
                dane.Add(new Foto(tmp2[0], tmp2[1]));
                tmp = reader.ReadLine();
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
