using HaliSahaApi.Data;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HaliSahaApi.Services
{
    public class RezervasyonTemizlemeServisi : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public RezervasyonTemizlemeServisi(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
           
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await GecmisVerileriTemizle();
                }
                catch (Exception ex)
                {
                    
                    Console.WriteLine($"[RezervasyonTemizlemeServisi] Hata: {ex.Message}");
                }

                await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
            }
        }

        private async Task GecmisVerileriTemizle()
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var suAn = DateTime.Now;
                bool degisiklikVar = false;

                // Süresi Geçmiş ve Onaylanmamış Rezervasyonları İptal Et
                var bekleyenRezervasyonlar = await context.Rezervasyonlar
                    .Where(r => r.durum == "beklemede")
                    .ToListAsync();

                foreach (var rez in bekleyenRezervasyonlar)
                {
                    // Maçın başlama zamanını hesapla
                    DateTime macBaslangicZamani = rez.tarih.Date.Add(rez.baslangic_saat);

                    // Eğer maç saati geçmişse ve hala 'beklemede' ise iptal et
                    if (macBaslangicZamani < suAn)
                    {
                        rez.durum = "iptal";
                        context.Entry(rez).State = EntityState.Modified;
                        degisiklikVar = true;
                    }
                }

                // ADIM: Süresi Geçmiş Maçların Bekleyen Davetlerini Reddet
                var gecmisDavetler = await context.Davetler
                    .Include(d => d.Rezervasyon)
                    .Where(d => d.Durum == "Bekliyor")
                    .ToListAsync();

                foreach (var davet in gecmisDavetler)
                {
                    if (davet.Rezervasyon != null)
                    {
                        // Maçın bitiş zamanını hesapla
                        DateTime macBitisZamani = davet.Rezervasyon.tarih.Date.Add(davet.Rezervasyon.bitis_saat);

                        // Eğer maç bitmişse, bu davetin bir anlamı kalmamıştır ->  Reddet
                        if (macBitisZamani < suAn)
                        {
                            davet.Durum = "Red";
                            context.Entry(davet).State = EntityState.Modified;
                            degisiklikVar = true;
                        }
                    }
                    else
                    {
                        // Eğer rezervasyon silinmişse daveti de iptal et
                        davet.Durum = "Red";
                        context.Entry(davet).State = EntityState.Modified;
                        degisiklikVar = true;
                    }
                }

                if (degisiklikVar)
                {
                    await context.SaveChangesAsync();
                    Console.WriteLine($"[{DateTime.Now}] Otomatik temizleme servisi çalıştı: Eski kayıtlar güncellendi.");
                }
            }
        }
    }
}