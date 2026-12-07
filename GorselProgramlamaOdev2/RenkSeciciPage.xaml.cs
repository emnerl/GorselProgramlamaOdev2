namespace GorselProgramlamaOdev2;

public partial class RenkSeciciPage : ContentPage
{
    public RenkSeciciPage()
    {
        InitializeComponent();
        // Baþlangýç RGB deðerleriyle arka plan ve renk kodunu günceller
        RengiGuncelle();
    }

    // Herhangi bir RGB slider'ý hareket ettiðinde renk anlýk olarak güncellenir
    private void OnRenkDegisti(object sender, ValueChangedEventArgs e)
    {
        RengiGuncelle();
    }

    // Slider deðerlerinden RGB renk üretip HEX kodunu ve sayfa arka planýný deðiþtirir
    private void RengiGuncelle()
    {
        if (sliderKirmizi == null || sliderYesil == null || sliderMavi == null || lblRenkKodu == null)
            return;

        int r = (int)Math.Round(sliderKirmizi.Value);
        int g = (int)Math.Round(sliderYesil.Value);
        int b = (int)Math.Round(sliderMavi.Value);

        // Yan etiketleri güncelle
        lblKirmizi.Text = r.ToString();
        lblYesil.Text = g.ToString();
        lblMavi.Text = b.ToString();

        // #RRGGBB formatýnda hex kod oluþtur
        string hexKod = $"#{r:X2}{g:X2}{b:X2}";
        lblRenkKodu.Text = hexKod;

        // Sayfanýn arka plan rengini dinamik olarak güncelle
        this.BackgroundColor = Color.FromRgb(r, g, b);
    }

    // Kopyala Butonu: Oluþturulan HEX renk kodunu panoya kopyalar
    private async void OnKopyalaClicked(object sender, EventArgs e)
    {
        try
        {
            string renk_kodu = lblRenkKodu.Text;

            // Validasyon: Renk kodu boþ mu kontrolü
            if (string.IsNullOrWhiteSpace(renk_kodu))
            {
                await DisplayAlert("Hata", "Kopyalanacak geçerli bir renk kodu bulunamadý.", "Tamam");
                return;
            }

            await Clipboard.SetTextAsync(renk_kodu);
            await DisplayAlert("Kopyalandý", $"{renk_kodu}", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Panoya kopyalama sýrasýnda hata oluþtu: {ex.Message}", "Tamam");
        }
    }

    // Rastgele Renk Butonu: 0-255 arasý rastgele RGB deðerleri atar
    private void OnRastgeleRenkClicked(object sender, EventArgs e)
    {
        sliderKirmizi.Value = Random.Shared.Next(0, 256);
        sliderYesil.Value = Random.Shared.Next(0, 256);
        sliderMavi.Value = Random.Shared.Next(0, 256);
    }
}