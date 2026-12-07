using System.Globalization;

namespace GorselProgramlamaOdev2;

public partial class KrediHesaplamaPage : ContentPage
{
    public KrediHesaplamaPage()
    {
        InitializeComponent();
        // Varsayýlan kredi türü olarak ilk seçeneði belirler
        pickerKrediTuru.SelectedIndex = 0;
    }

    // Vade slider'ý deðiþtikçe etiketi anlýk tam sayý olarak günceller
    private void OnVadeChanged(object sender, ValueChangedEventArgs e)
    {
        if (lblVadeDegeri == null) return;

        int vadeAy = (int)Math.Round(e.NewValue);
        lblVadeDegeri.Text = $"{vadeAy} Ay";
    }

    // Hesapla butonuna týklandýðýnda validasyon ve kredi formülünü çalýþtýrýr
    private async void OnHesaplaClicked(object sender, EventArgs e)
    {
        try
        {
            // 1. Validasyon: Kredi türü seçili mi?
            if (pickerKrediTuru.SelectedIndex == -1)
            {
                await DisplayAlert("Eksik Bilgi", "Lütfen bir kredi türü seçiniz.", "Tamam");
                return;
            }

            // 2. Validasyon: Kredi tutarý boþ veya geçersiz mi? (Nokta ve virgül destekli)
            string tutarMetin = entryTutar.Text?.Trim().Replace(',', '.') ?? "";
            if (!double.TryParse(tutarMetin, NumberStyles.Any, CultureInfo.InvariantCulture, out double tutar) || tutar <= 0)
            {
                await DisplayAlert("Hatalý Giriþ", "Lütfen 0'dan büyük, geçerli bir kredi tutarý giriniz.", "Tamam");
                return;
            }

            // 3. Validasyon: Faiz oraný boþ veya geçersiz mi?
            string faizMetin = entryFaizOrani.Text?.Trim().Replace(',', '.') ?? "";
            if (!double.TryParse(faizMetin, NumberStyles.Any, CultureInfo.InvariantCulture, out double oran) || oran <= 0)
            {
                await DisplayAlert("Hatalý Giriþ", "Lütfen 0'dan büyük, geçerli bir faiz oraný giriniz.", "Tamam");
                return;
            }

            // 4. Validasyon: Vade kontrolü
            int vade = (int)Math.Round(sliderVade.Value);
            if (vade < 1)
            {
                await DisplayAlert("Hatalý Giriþ", "Vade en az 1 ay olmalýdýr.", "Tamam");
                return;
            }

            // Seçilen kredi türüne göre KKDF ve BSMV vergi oranlarýný belirle
            double kkdf = 0;
            double bsmv = 0;
            string secilenTur = pickerKrediTuru.SelectedItem.ToString() ?? "";

            switch (secilenTur)
            {
                case "Ýhtiyaç Kredisi":
                    kkdf = 0.15; // %15
                    bsmv = 0.10; // %10
                    break;
                case "Konut Kredisi":
                    kkdf = 0.0;  // %0
                    bsmv = 0.0;  // %0
                    break;
                case "Taþýt Kredisi":
                    kkdf = 0.15; // %15
                    bsmv = 0.05; // %5
                    break;
                case "Ticari Kredisi":
                    kkdf = 0.0;  // %0
                    bsmv = 0.05; // %5
                    break;
            }

            // Ödevde verilen brüt faiz, aylýk taksit ve toplam ödeme formülleri
            double brutFaiz = (oran + (oran * bsmv) + (oran * kkdf)) / 100.0;
            double taksit = ((Math.Pow(1 + brutFaiz, vade) * brutFaiz) / (Math.Pow(1 + brutFaiz, vade) - 1)) * tutar;
            double toplamOdeme = taksit * vade;
            double toplamFaiz = toplamOdeme - tutar;

            // Hesaplama taþma (Infinity/NaN) kontrolü
            if (double.IsNaN(taksit) || double.IsInfinity(taksit))
            {
                await DisplayAlert("Hesaplama Hatasý", "Girilen deðerlerle hesaplama yapýlamadý. Lütfen deðerleri kontrol ediniz.", "Tamam");
                return;
            }

            // Sonuçlarý kullanýcýya 2 ondalýk basamaklý para formatýnda göster
            lblAylikTaksit.Text = $"{taksit:N2} ?";
            lblToplamOdeme.Text = $"{toplamOdeme:N2} ?";
            lblToplamFaiz.Text = $"{toplamFaiz:N2} ?";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Beklenmeyen Hata", $"Ýþlem sýrasýnda bir hata oluþtu: {ex.Message}", "Tamam");
        }
    }
}