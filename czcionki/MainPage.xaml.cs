using System;

namespace czcionki;

public partial class MainPage : ContentPage
{
    string[] texts = { "guten tag", "heloł", "buenos dias" };
    int index = 0;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnSliderChanged(object sender, ValueChangedEventArgs e)
    {
        int value = (int)e.NewValue;
        sizeLabel.Text = "Rozmiar: " + value;
        quoteLabel.FontSize = value;
    }

    private void OnButtonClicked(object sender, EventArgs e)
    {
        index++;
        if (index >= texts.Length)
            index = 0;

        quoteLabel.Text = texts[index];
    }
}