using System.Net.Http;
using System.Net.Http.Json;

namespace BayiStok.Masaustu;

// API isteği reddettiğinde (örneğin stok yetersizse) oluşan hata.
public class ApiHatasi(string mesaj) : Exception(mesaj);

// Ekranın API ile konuşan parçası. Ekran veritabanına doğrudan bağlanmaz, her şeyi API'den ister.
public class ApiIstemcisi(string adres)
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri(adres),
        Timeout = TimeSpan.FromSeconds(15)
    };

    public async Task<List<Urun>> UrunleriGetir()
    {
        return await _http.GetFromJsonAsync<List<Urun>>("api/urunler") ?? [];
    }

    public async Task<List<Bayi>> BayileriGetir()
    {
        return await _http.GetFromJsonAsync<List<Bayi>>("api/bayiler") ?? [];
    }

    public async Task<SiparisSonucu> SiparisVer(int bayiId, IEnumerable<SepetSatiri> sepet)
    {
        var istek = new
        {
            BayiId = bayiId,
            Kalemler = sepet.Select(s => new { s.UrunId, s.Miktar }).ToList()
        };

        using var cevap = await _http.PostAsJsonAsync("api/siparisler", istek);
        if (!cevap.IsSuccessStatusCode)
            throw new ApiHatasi(await cevap.Content.ReadAsStringAsync());

        return (await cevap.Content.ReadFromJsonAsync<SiparisSonucu>())!;
    }
}
