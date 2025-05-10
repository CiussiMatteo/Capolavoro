using Microsoft.Maui.Controls;

namespace MauiApp1;

public partial class RisultatoPage : ContentPage
{
    private string imageSource;
    private string descrizioneAI;

    public RisultatoPage(string imageSource, string descrizioneAI)
    {
        InitializeComponent();
        this.imageSource = imageSource;
        this.descrizioneAI = descrizioneAI;

        SelectedImage.Source = ImageSource.FromFile(imageSource);
        DescrizioneLabel.Text = descrizioneAI;
        UserInput.Text = descrizioneAI;
    }

    private async void Conferma_Clicked(object sender, EventArgs e)
    {
        try
        {
            string testoFinale = UserInput.Text;

            if (string.IsNullOrWhiteSpace(testoFinale))
            {
                await DisplayAlert("Errore", "Inserisci un testo da analizzare.", "OK");
                return;
            }

            descrizioneAI = testoFinale;

            string rispostaGemini = await GeminiService.AnalizzaTesto($"Fornisci informazioni su questa opera d'arte: {descrizioneAI}. Includi dettagli sull'artista, il periodo storico/movimento artistico e 2-3 fatti interessanti o interpretazioni comuni.");

            InformazioniLabel.Text = rispostaGemini;
            InformazioniLabel.IsVisible = true;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Errore", $"Errore durante l'analisi testuale: {ex.Message}", "OK");
        }
    }
}
