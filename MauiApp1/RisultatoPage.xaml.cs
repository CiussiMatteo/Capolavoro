using Microsoft.Maui.Controls;

namespace MauiApp1;

public partial class RisultatoPage : ContentPage
{
    private string descrizioneCorrente;

    public RisultatoPage(string ImmagineS, string descrizioneAI)
    {
        InitializeComponent();
        descrizioneCorrente = descrizioneAI;

        ImmagineSelezionata.Source = ImageSource.FromFile(ImmagineS);
        AggiungiMessaggioGemini(descrizioneAI);
    }

    private async void Conferma_Clicked(object sender, EventArgs e)
    {
        try
        {
            string testoFinale = InputUtenteEnt.Text;

            if (string.IsNullOrWhiteSpace(testoFinale))
            {
                await DisplayAlert("Errore", "Inserisci un testo da analizzare.", "OK");
                return;
            }

            descrizioneCorrente = testoFinale;

            AggiungiMessaggioUtente(testoFinale);

            string rispostaGemini = await GeminiService.AnalizzaTesto(
                $"Fornisci informazioni su questa opera d'arte: {descrizioneCorrente}. Includi dettagli sull'artista, il periodo storico/movimento artistico e 2-3 fatti interessanti o interpretazioni comuni."
            );

            AggiungiMessaggioGemini("ATTENZIONE, l'analisi di un opera d'arte senza contesto può essere molto difficile per un ai, controllare le risposte prima di affidarcisi \n" + rispostaGemini);

            InputUtenteEnt.Text = "";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Errore", $"Errore durante l'analisi testuale: {ex.Message}", "OK");
        }
    }

    private void AggiungiMessaggioUtente(string testo)
    {
        var label = new Label
        {
            Text = testo,
            FontSize = 16,
            TextColor = Colors.White,
            BackgroundColor = Colors.SteelBlue,
            Padding = 10,
            HorizontalOptions = LayoutOptions.End,
            HorizontalTextAlignment = TextAlignment.End,
            MaximumWidthRequest = 600,
            Margin = new Thickness(0, 5)
        };

        Chat.Children.Add(label);
    }

    private void AggiungiMessaggioGemini(string testo)
    {
        var label = new Label
        {
            Text = testo,
            FontSize = 16,
            TextColor = Colors.Black,
            BackgroundColor = Colors.LightGray,
            Padding = 10,
            HorizontalOptions = LayoutOptions.Start,
            HorizontalTextAlignment = TextAlignment.Start,
            MaximumWidthRequest = 600,
            Margin = new Thickness(0, 5)
        };

        Chat.Children.Add(label);
    }
}
