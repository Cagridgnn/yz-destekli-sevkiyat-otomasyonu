using Lojistik.Entities;
using Lojistik.Infrastructure;
using Lojistik.Interface;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lojistik.Service
{
    public class SSofor : ISoforService
    {
        private readonly LojistikDbContext _context;

        public SSofor()
        {
            _context = new LojistikDbContext();
        }

        public string Ekle(Sofor sofor)
        {
            try
            {
                _context.Soforler.Add(sofor);
                _context.SaveChanges();
                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Şoför eklenirken hata oluştu: {ex.Message}";
            }
        }

        public string Getir(int id, out Sofor sofor)
        {
            sofor = null;
            try
            {
                sofor = _context.Soforler.Find(id);
                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Şoför getirilirken hata oluştu: {ex.Message}";
            }
        }

        public string Guncelle(Sofor sofor)
        {
            try
            {
                _context.Soforler.Update(sofor);
                _context.SaveChanges();
                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Şoför güncellenirken hata oluştu: {ex.Message}";
            }
        }

        public string Listele(out List<Sofor> soforListesi)
        {
            soforListesi = null;
            try
            {
                soforListesi = _context.Soforler.ToList();
                return string.Empty;
            }
            catch (Exception ex)
            {
                soforListesi = new List<Sofor>();
                return $"Şoförler listelenirken hata oluştu: {ex.Message}";
            }
        }

        public string Sil(int id)
        {
            try
            {
                // Silme ilişkili sevkiyatları da (cascade) sileceği için önce kontrol edilir
                int sevkiyatSayisi = _context.Sevkiyatlar.Count(s => s.SoforId == id);
                if (sevkiyatSayisi > 0)
                    return $"Bu şoföre ait {sevkiyatSayisi} sevkiyat var. Önce bu sevkiyatları silin veya başka kayda aktarın.";
                if (_context.Kullanicilar.Any(k => k.SoforId == id))
                    return "Bu şoföre bağlı bir kullanıcı hesabı var, önce hesabı kaldırın.";
                var sofor = _context.Soforler.Find(id);
                if (sofor != null)
                {
                    _context.Soforler.Remove(sofor);
                    _context.SaveChanges();
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Şoför silinirken hata oluştu: {ex.Message}";
            }
        }
    }
}
