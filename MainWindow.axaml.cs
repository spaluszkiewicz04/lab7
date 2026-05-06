using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Collections.Generic;
using System.Linq;

namespace lab7;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    public void ButtonClicked(object source, RoutedEventArgs args)
    {

        string dnaInput = DnaInputTextBox.Text?.ToUpper().Replace(" ", "").Replace("\n", "").Replace("\r", "") ?? "";

        if (string.IsNullOrEmpty(dnaInput) || dnaInput.Length < 4)
        {
            ResultsTextBlock.Text = "Niepoprawna sekwencja DNA";
            return;
        }

        Dictionary<string, int> sequenceCounts = new Dictionary<string, int>();

        for (int i = 0; i <= dnaInput.Length - 4; i++)
        {
            string currentSequence = dnaInput.Substring(i, 4);

            if (currentSequence.All(c => c == 'A' || c == 'C' || c == 'G' || c == 'T'))
            {
                if (sequenceCounts.ContainsKey(currentSequence))
                {
                    sequenceCounts[currentSequence]++;
                }
                else
                {
                    sequenceCounts[currentSequence] = 1;
                }
            }
        }

        if (sequenceCounts.Count == 0)
        {
            ResultsTextBlock.Text = "Nie znaleziono poprawnych sekwencji (A, C, G, T)";
            return;
        }

        string resultText = "";

        foreach (var kvp in sequenceCounts.OrderByDescending(x => x.Value))
        {
            resultText += $"{kvp.Key}: {kvp.Value}\n";
        }

        ResultsTextBlock.Text = resultText;
    }
}