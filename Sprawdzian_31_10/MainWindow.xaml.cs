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
using Microsoft.Win32;

namespace Sprawdzian_31_10;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public string Gender { get; set; }
    public DateTime DateOfBirth { get; set; }
    public int Age { get; set; }
    public int ControlSum { get; set; }

    public MainWindow()
    {
        InitializeComponent();
    }

    private void CheckPesel_ButtonClick(object sender, RoutedEventArgs e)
    {
        string pesel = UserInputTextBox.Text;

        if (String.IsNullOrEmpty(pesel.Trim()))
        {
            MessageBox.Show("Podaj numer PESEL");
            return;
        }
        
        if (pesel.Length != 11)
        {
            MessageBox.Show("Numer PESEL musi mieć 11 cyfr");
            return;
        }

        try
        {
            long.Parse(pesel);
        }
        catch (FormatException)
        {
            MessageBox.Show("Numer PESEL musi składać się tylko z cyfr");
            return;
        }
        
        PeselAnalyzer peselAnalyzer = new PeselAnalyzer(pesel);
        Gender = peselAnalyzer.GetGender();
        DateOfBirth = peselAnalyzer.GetDateOfBirth();
        ControlSum = peselAnalyzer.GetControlSum();
        Age = peselAnalyzer.GetAge(DateOfBirth);

        GenderLabel.Content = Gender;
        DateOfBirthLabel.Content = DateOfBirth.ToShortDateString();
        AgeLabel.Content = Age.ToString();

        if (peselAnalyzer.IsValid())
        {
            SumLabel.Content = $"{ControlSum.ToString()} (PESEL Poprawny)";
            SumLabel.Background = Brushes.Green;
            SumLabel.Foreground = Brushes.White;
        }
        else
        {
            SumLabel.Content = $"{ControlSum.ToString()} (PESEL Niepoprawny)";
            SumLabel.Background = Brushes.Red;
            SumLabel.Foreground = Brushes.White;
        }
    }

    private void SaveToFileButton_Click(object sender, RoutedEventArgs e)
    {
        if (String.IsNullOrEmpty(Gender) || String.IsNullOrEmpty(DateOfBirth.ToString()) ||
            String.IsNullOrEmpty(Age.ToString()) || String.IsNullOrEmpty(ControlSum.ToString()))
        {
            MessageBox.Show("Brak danych do zapisania. Sprawdź najpierw PESEL.");
            return;
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Dane z PESEL:");
        sb.AppendLine($"Płeć: {Gender}");
        sb.AppendLine($"Data urodzenia: {DateOfBirth.ToShortDateString()}");
        sb.AppendLine($"Wiek: {Age}");
        sb.AppendLine($"Suma kontrolna: {ControlSum}");

        SaveFileDialog saveFileDialog = new SaveFileDialog();
        saveFileDialog.Filter = "Pliki tekstowe (*.txt)|*.txt|Wszystkie pliki (*.*)|*.*";
        if (saveFileDialog.ShowDialog() == true)
        {
            System.IO.File.WriteAllText(saveFileDialog.FileName, sb.ToString());
            MessageBox.Show("Dane zostały zapisane pomyślnie.");
        }
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        UserInputTextBox.Clear();
        GenderLabel.Content = "";
        DateOfBirthLabel.Content = "";
        AgeLabel.Content = "";
        SumLabel.Content = "";
        
        Gender = "";
        DateOfBirth = DateTime.MinValue;
        Age = 0;
        ControlSum = 0;
        
        SumLabel.Foreground = Brushes.Black;
        SumLabel.Background = Brushes.Transparent;
    }
}