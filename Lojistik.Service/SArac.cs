using Lojistik.Entities;
using Lojistik.Infrastructure;
using Lojistik.Interface;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lojistik.Service
{
    public class SArac : IAracService
    {
        private readonly LojistikDbContext _context;

        public SArac()
        {
            _context = new LojistikDbContext();
        }

        public string Ekle(Arac arac)
        {
            try
            {
                _context.Araclar.Add(arac);
                _context.SaveChanges();
                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Araç eklenirken hata oluştu: {ex.Message}";
            }
        }

        public string Getir(int id, out Arac arac)
        {
            arac = null;
            try
            {
                arac = _context.Araclar.Find(id);
                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Araç getirilirken hata oluştu: {ex.Message}";
            }
        }

        public string Guncelle(Arac arac)
        {
            try
            {
                _context.Araclar.Update(arac);
                _context.SaveChanges();
                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Araç güncellenirken hata oluştu: {ex.Message}";
            }
        }

        public string Listele(out List<Arac> aracListesi)
        {
            aracListesi = null;
            try
            {
                aracListesi = _context.Araclar.ToList();
                return string.Empty;
            }
            catch (Exception ex)
            {
                aracListesi = new List<Arac>();
                return $"Araçlar listelenirken hata oluştu: {ex.Message}";
            }
        }

        public string Sil(int id)
        {
            try
            {
                // Silme ilişkili sevkiyatları da (cascade) sileceği için önce kontrol edilir
                int sevkiyatSayisi = _context.Sevkiyatlar.Count(s => s.AracId == id);
                if (sevkiyatSayisi > 0)
                    return $"Bu araca ait {sevkiyatSayisi} sevkiyat var. Önce bu sevkiyatları silin veya başka kayda aktarın.";
                var arac = _context.Araclar.Find(id);
                if (arac != null)
                {
                    _context.Araclar.Remove(arac);
                    _context.SaveChanges();
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Araç silinirken hata oluştu: {ex.Message}";
            }
        }
    }
}
