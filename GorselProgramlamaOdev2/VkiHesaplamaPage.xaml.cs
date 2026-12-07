namespace GorselProgramlamaOdev2;

public partial class VkiHesaplamaPage : ContentPage
{
    public VkiHesaplamaPage()
    {
        InitializeComponent();
        // Sayfa açýldýðýnda varsayýlan deðerlerle (70 kg, 170 cm) ilk hesaplamayý yapar
        VkiHesapla();
    }

    // Kilo veya boy slider'ý hareket ettikçe anlýk olarak tetiklenir
    private void OnVkiParametreDegisti(object sender, ValueChangedEventArgs e)
    {
        VkiHesapla();
    }

    // VKÝ deðerini ve kategori durumunu hesaplayýp ekrana yansýtýr
    private void VkiHesapla()
    {
        // Bileþenler henüz baþlatýlmadýysa NullReferenceException önlenir
        if (sliderKilo == null || sliderBoy == null || lblVkiDeger == null) return;

        try
        {
            double kilo = Math.Round(sliderKilo.Value, 1);
            double boyCm = Math.Round(sliderBoy.Value, 1);

            // Etiketleri güncel slider deðerleriyle güncelle
            lblKiloDeger.Text = $"{kilo:F1} kg";
            lblBoyDeger.Text = $"{boyCm:F1} cm";

            // Validasyon: Sýfýra bölme ve geçersiz deðer kontrolü
            if (kilo <= 0 || boyCm <= 0)
            {
                lblVkiDeger.Text = "-";
                lblVkiDurum.Text = "Geçersiz Deðer";
                return;
            }

            // Boy deðerini santimetreden metreye çevirip VKÝ hesapla
            double boyMetre = boyCm / 100.0;
            double vki = kilo / (boyMetre * boyMetre);

            lblVkiDeger.Text = $"{vki:F2}";

            // Ödevdeki aralýklara göre VKÝ durumunu ve kart rengini belirle
            string durum;
            Color kartRengi;

            if (vki < 16)
            {
                durum = "Ýleri Düzeyde Zayýf";
                kartRengi = Color.FromArgb("#2563EB");
            }
            else if (vki < 17)
            {
                durum = "Orta Düzeyde Zayýf";
                kartRengi = Color.FromArgb("#3B82F6");
            }
            else if (vki < 18.5)
            {
                durum = "Hafif Düzeyde Zayýf";
                kartRengi = Color.FromArgb("#0284C7");
            }
            else if (vki < 25)
            {
                durum = "Normal Kilolu";
                kartRengi = Color.FromArgb("#0F766E");
            }
            else if (vki < 30)
            {
                durum = "Hafif Þiþman / Fazla Kilolu";
                kartRengi = Color.FromArgb("#D97706");
            }
            else if (vki < 35)
            {
                durum = "1. Derecede Obez";
                kartRengi = Color.FromArgb("#EA580C");
            }
            else if (vki < 40)
            {
                durum = "2. Derecede Obez";
                kartRengi = Color.FromArgb("#DC2626");
            }
            else
            {
                durum = "3. Derecede Obez / Morbid Obez";
                kartRengi = Color.FromArgb("#991B1B");
            }

            lblVkiDurum.Text = durum;
            borderSonuc.BackgroundColor = kartRengi;
        }
        catch (Exception)
        {
            lblVkiDeger.Text = "Hata";
            lblVkiDurum.Text = "Hesaplanamadý";
        }
    }
}