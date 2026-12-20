using Lojistik.Entities;
using Lojistik.Infrastructure;
using Lojistik.Interface;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lojistik.Service
{
    public class SLog : ILogService
    {
        private readonly LojistikDbContext _context;

        public SLog()
        {
            _context = new LojistikDbContext();
        }

        public string Log(string seviye, string islemTuru, string mesaj, string kullaniciAdi)
        {
            try
            {
                var log = new SystemLog
                {
                    Tarih = DateTime.Now,
                    Seviye = seviye,
                    IslemTuru = islemTuru,
                    Mesaj = mesaj,
                    KullaniciAdi = kullaniciAdi
                };
                _context.SystemLogs.Add(log);
                _context.SaveChanges();
                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Log hatası: {ex.Message}";
            }
        }

        public string Listele(out List<SystemLog> logs)
        {
            logs = null;
            try
            {
                // En yeniden eskiye doğru sırala
                logs = _context.SystemLogs.OrderByDescending(l => l.Tarih).ToList();
                return string.Empty;
            }
            catch (Exception ex)
            {
                logs = new List<SystemLog>();
                return $"Log listeleme hatası: {ex.Message}";
            }
        }
        
        public string Info(string islemTuru, string mesaj, string kullaniciAdi) => Log("Info", islemTuru, mesaj, kullaniciAdi);
        public string Warning(string islemTuru, string mesaj, string kullaniciAdi) => Log("Warning", islemTuru, mesaj, kullaniciAdi);
        public string Error(string islemTuru, string mesaj, string kullaniciAdi) => Log("Error", islemTuru, mesaj, kullaniciAdi);
    }
}
