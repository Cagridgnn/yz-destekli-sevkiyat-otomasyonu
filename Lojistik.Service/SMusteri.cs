using Lojistik.Entities;
using Lojistik.Infrastructure;
using Lojistik.Interface;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lojistik.Service
{
    public class SMusteri : IMusteriService
    {
        private readonly LojistikDbContext _context;

        public SMusteri()
        {
            _context = new LojistikDbContext();
        }

        public string Ekle(Musteri musteri)
        {
            try
            {
                _context.Musteriler.Add(musteri);
                _context.SaveChanges();
                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Müşteri eklenirken hata oluştu: {ex.Message}";
            }
        }

        public string Getir(int id, out Musteri musteri)
        {
            musteri = null;
            try
            {
                musteri = _context.Musteriler.Find(id);
                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Müşteri getirilirken hata oluştu: {ex.Message}";
            }
        }

        public string Guncelle(Musteri musteri)
        {
            try
            {
                _context.Musteriler.Update(musteri);
                _context.SaveChanges();
                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Müşteri güncellenirken hata oluştu: {ex.Message}";
            }
        }

        public string Listele(out List<Musteri> musteriListesi)
        {
            musteriListesi = null;
            try
            {
                musteriListesi = _context.Musteriler.ToList();
                return string.Empty;
            }
            catch (Exception ex)
            {
                musteriListesi = new List<Musteri>();
                return $"Müşteriler listelenirken hata oluştu: {ex.Message}";
            }
        }

        public string Sil(int id)
        {
            try
            {
                // Silme ilişkili sevkiyatları da (cascade) sileceği için önce kontrol edilir
                int sevkiyatSayisi = _context.Sevkiyatlar.Count(s => s.MusteriId == id);
                if (sevkiyatSayisi > 0)
                    return $"Bu müşteriye ait {sevkiyatSayisi} sevkiyat var. Önce bu sevkiyatları silin veya başka kayda aktarın.";
                var musteri = _context.Musteriler.Find(id);
                if (musteri != null)
                {
                    _context.Musteriler.Remove(musteri);
                    _context.SaveChanges();
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Müşteri silinirken hata oluştu: {ex.Message}";
            }
        }
    }
}
