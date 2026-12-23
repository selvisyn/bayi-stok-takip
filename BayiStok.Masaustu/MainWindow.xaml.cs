using System.Collections.ObjectModel;
using System.Globalization;
using System.Net.Http;
using System.Windows;

namespace BayiStok.Masaustu;

public partial class MainWindow : Window
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    private readonly ApiIstemcisi _api = new("https://localhost:7281/");
    private readonly ObservableCollection<SepetSatiri> _sepet = [];

    public MainWindow()
    {
        InitializeComponent();
        SepetTablosu.ItemsSource = _sepet;
    }

    private async void Pencere_Loaded(object sender, RoutedEventArgs e)
    {
        // API ile ekran birlikte başlatılınca API birkaç saniye geç açılabilir, o yüzden birkaç kez dene.
        DurumYazisi.Text = "API bekleniyor...";
        for (var deneme = 1; deneme <= 10; deneme++)
        {
            if (await VerileriYukle())
                return;
            await Task.Delay(1000);
        }
    }

    private async void Yenile_Click(object sender, RoutedEventArgs e)
    {
        await VerileriYukle();
    }

    // Seçili ürünü sepete ekler. Ürün sepette varsa miktarını artırır.
    private void SepeteEkle_Click(object sender, RoutedEventArgs e)
    {
        if (UrunTablosu.SelectedItem is not Urun urun)
        {
            DurumYazisi.Text = "Önce soldaki listeden bir ürün seçin.";
            return;
        }

        if (!int.TryParse(MiktarKutusu.Text, out var miktar) || miktar < 1 || miktar > 100000)
        {
            DurumYazisi.Text = "Miktar 1 ile 100000 arasında bir tam sayı olmalı.";
            return;
        }

        var eski = _sepet.FirstOrDefault(s => s.UrunId == urun.Id);
        if (eski is null)
            _sepet.Add(new SepetSatiri(urun.Id, urun.Ad, miktar, urun.BirimFiyat));
        else
            _sepet[_sepet.IndexOf(eski)] = eski with { Miktar = eski.Miktar + miktar };

        MiktarKutusu.Text = "1";
        DurumYazisi.Text = $"{urun.Ad} sepete eklendi.";
        ToplamiGuncelle();
    }

    private void SepetiBosalt_Click(object sender, RoutedEventArgs e)
    {
        _sepet.Clear();
        ToplamiGuncelle();
    }

    private async void SiparisVer_Click(object sender, RoutedEventArgs e)
    {
        if (BayiKutusu.SelectedItem is not Bayi bayi)
        {
            DurumYazisi.Text = "Önce bir bayi seçin.";
            return;
        }

        if (_sepet.Count == 0)
        {
            DurumYazisi.Text = "Sepet boş.";
            return;
        }

        // Çift tıklamada iki sipariş gitmesin.
        SiparisDugmesi.IsEnabled = false;
        try
        {
            var sonuc = await _api.SiparisVer(bayi.Id, _sepet);
            _sepet.Clear();
            ToplamiGuncelle();

            if (await VerileriYukle())
                DurumYazisi.Text = $"{sonuc.Id} numaralı sipariş oluşturuldu. Toplam: {sonuc.Toplam.ToString("N2", Turkce)} TL";
        }
        catch (ApiHatasi hata)
        {
            MessageBox.Show(hata.Message, "Sipariş verilemedi", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (Exception hata) when (hata is HttpRequestException or TaskCanceledException)
        {
            DurumYazisi.Text = "API'ye ulaşılamadı. Tekrar göndermeden önce siparişin kaydolup kaydolmadığını kontrol edin.";
        }
        finally
        {
            SiparisDugmesi.IsEnabled = true;
        }
    }

    // Ürünleri ve bayileri API'den yeniden okur. Başarılıysa true döner.
    private async Task<bool> VerileriYukle()
    {
        try
        {
            var urunler = await _api.UrunleriGetir();
            var bayiler = await _api.BayileriGetir();
            var seciliBayi = (BayiKutusu.SelectedItem as Bayi)?.Id;

            UrunTablosu.ItemsSource = urunler;
            BayiKutusu.ItemsSource = bayiler;
            BayiKutusu.SelectedItem = bayiler.FirstOrDefault(b => b.Id == seciliBayi);

            DurumYazisi.Text = $"{urunler.Count} ürün, {bayiler.Count} bayi yüklendi.";
            return true;
        }
        catch (Exception hata) when (hata is HttpRequestException or TaskCanceledException)
        {
            DurumYazisi.Text = "API'ye ulaşılamadı. BayiStok.Api projesinin çalıştığından emin olun.";
            return false;
        }
    }

    private void ToplamiGuncelle()
    {
        ToplamYazisi.Text = $"Toplam: {_sepet.Sum(s => s.Tutar).ToString("N2", Turkce)} TL";
    }
}
