using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        private string imagePath = string.Empty;

        public MainPage()
        {
            InitializeComponent();
        }

        public async Task<bool> PermessiFotocamera()
        {
            var statusF = await Permissions.CheckStatusAsync<Permissions.Camera>();
            if (statusF != PermissionStatus.Granted)
            {
                statusF = await Permissions.RequestAsync<Permissions.Camera>();
            }
            return statusF == PermissionStatus.Granted;
        }

        public async Task<bool> PermessiGalleria()
        {
            var statusG = await Permissions.CheckStatusAsync<Permissions.Photos>();
            if (statusG != PermissionStatus.Granted)
            {
                statusG = await Permissions.RequestAsync<Permissions.Photos>();
            }
            return statusG == PermissionStatus.Granted;
        }

        private async void ImmagineFotocamera_Clicked_1(object sender, EventArgs e)
        {
            try
            {
                if (await PermessiFotocamera())
                {
                    var foto = await MediaPicker.CapturePhotoAsync();
                    if (foto != null)
                    {
                            var fotoStream = await foto.OpenReadAsync();
                            Immaginefotocamera.Source = ImageSource.FromStream(() => fotoStream);
                            ImmagineEBtnFotocamera.IsVisible = true;
                        imagePath = foto.FullPath;
                    }
                }
            }
            catch (Exception ecc)
            {
                await DisplayAlert("ERRORE", $"Impossibile selezionare l'immagine: {ecc.Message}", "OK");
            }
        }

        private async void ImmagineDaGalleria_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (await PermessiGalleria())
                {
                    var result = await MediaPicker.PickPhotoAsync();
                    if (result != null)
                    {
                        var stream = await result.OpenReadAsync();
                        ImgGalleria.Source = ImageSource.FromStream(() => stream);
                        ImgEBtnGalleria.IsVisible = true;
                        imagePath = result.FullPath;
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Errore", ex.Message, "OK");
            }
        }

        private void btnElimina_Clicked(object sender, EventArgs e)
        {
            Immaginefotocamera.Source = null;
            ImmagineEBtnFotocamera.IsVisible = false;
            imagePath = string.Empty;
        }

        private void btnEliminaGalleria_Clicked(object sender, EventArgs e)
        {
            ImgEBtnGalleria.IsVisible = false;
            ImgGalleria.Source = null;
            imagePath = string.Empty;
        }
        private async void btnProcedi_Clicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(imagePath))
            {
                try
                {
                    byte[] imageBytes = File.ReadAllBytes(imagePath);
                    string base64Image = Convert.ToBase64String(imageBytes);
                    string descrizioneAI = await GeminiService.AnalizzaImmagine(base64Image);
                    await Navigation.PushAsync(new RisultatoPage(imagePath, descrizioneAI));
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Errore", $"Errore durante l'analisi dell'immagine: {ex.Message}", "OK");
                }
            }
            else
            {
                await DisplayAlert("Attenzione", "Seleziona prima un'immagine!", "OK");
            }
        }
    }
}
