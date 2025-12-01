using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using Microsoft.Maui.Controls;
using Notatnik.Models;

namespace Notatnik.Views
{
    public partial class CountersPage : ContentPage
    {
        private const string FILE_NAME = "counters.json";
        private string FilePath => Path.Combine(FileSystem.AppDataDirectory, FILE_NAME);

        public ObservableCollection<CounterModel> Counters { get; set; } = new ObservableCollection<CounterModel>();

        public CountersPage()
        {
            InitializeComponent();
            CountersCollection.ItemsSource = Counters;
            LoadCounters();
        }

        private void LoadCounters()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    var json = File.ReadAllText(FilePath);
                    var list = JsonSerializer.Deserialize<CounterModel[]>(json);
                    Counters.Clear();
                    if (list != null)
                        foreach (var c in list) Counters.Add(c);
                }
            }
            catch (Exception ex)
            {
                StatusLabel.Text = $"Load error: {ex.Message}";
                StatusLabel.IsVisible = true;
            }
        }

        private void SaveCounters()
        {
            try
            {
                var arr = new CounterModel[Counters.Count];
                Counters.CopyTo(arr, 0);
                var json = JsonSerializer.Serialize(arr, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FilePath, json);
            }
            catch (Exception ex)
            {
                StatusLabel.Text = $"Save error: {ex.Message}";
                StatusLabel.IsVisible = true;
            }
        }

        private void OnPlusClicked(object sender, EventArgs e)
        {
            if (sender is Button b && b.BindingContext is CounterModel cm)
            {
                cm.Value++;
                CountersCollection.ItemsSource = null;
                CountersCollection.ItemsSource = Counters;
                SaveCounters();
            }
        }

        private void OnMinusClicked(object sender, EventArgs e)
        {
            if (sender is Button b && b.BindingContext is CounterModel cm)
            {
                cm.Value--;
                CountersCollection.ItemsSource = null;
                CountersCollection.ItemsSource = Counters;
                SaveCounters();
            }
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            string name = await DisplayPromptAsync("Nowy Licznik", "Nazwa:", "OK", "Anuluj", "Licznik", -1, Keyboard.Text, "");
            if (string.IsNullOrWhiteSpace(name)) return;
            string initStr = await DisplayPromptAsync("Wartoœæ Startowa", "WprowadŸ wartoœæ startow¹:", "OK", "Anuluj", "0", -1, Keyboard.Numeric, "0");
            if (initStr == null) return;
            if (!int.TryParse(initStr, out int initial)) initial = 0;
            var cm = new CounterModel { Name = name, Value = initial, InitialValue = initial };
            Counters.Add(cm);
            CountersCollection.ItemsSource = null;
            CountersCollection.ItemsSource = Counters;
            SaveCounters();
        }
    }
}
