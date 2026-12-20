using Lojistik.Entities;
using Lojistik.Infrastructure;
using Lojistik.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lojistik.Service
{
    public class SSevkiyat : ISevkiyatService
    {
        private readonly LojistikDbContext _context;

        public SSevkiyat()
        {
            _context = new LojistikDbContext();
        }

        public string Ekle(Sevkiyat sevkiyat)
        {
            try
            {
                // Validasyon: Tarih Kontrolü
                // Validasyon: Tarih Kontrolü
                if (sevkiyat.TahminiVaris.HasValue && sevkiyat.TahminiVaris < sevkiyat.CikisTarihi)
                {
                    return "Hata: Tahmini varış tarihi, çıkış tarihinden önce olamaz.";
                }

                // 1. Kapasite Kontrolü
                var arac = _context.Araclar.Find(sevkiyat.AracId);
                if (arac != null && sevkiyat.YukMiktariKg > arac.KapasiteKg)
                {
                    return $"Hata: Yük miktarı ({sevkiyat.YukMiktariKg} kg), aracın kapasitesini ({arac.KapasiteKg} kg) aşıyor.";
                }

                // 2. Çifte Rezervasyon Kontrolü
                if (sevkiyat.TahminiVaris.HasValue)
                {
                    var cakismaVarMi = _context.Sevkiyatlar.Any(s =>
                        (s.AracId == sevkiyat.AracId || s.SoforId == sevkiyat.SoforId) &&
                        s.SevkiyatId != sevkiyat.SevkiyatId && // Güncelleme durumu için de güvenli olsun (gerçi bu Ekle metodu ama kopyala yapıştırda mantık aynı)
                        s.Durum != "Teslim Edildi" && // Teslim edilenler çakışma yaratmaz (varsayım)
                        s.CikisTarihi <= sevkiyat.TahminiVaris.Value &&
                        (s.TahminiVaris ?? s.CikisTarihi) >= sevkiyat.CikisTarihi
                    );

                    if (cakismaVarMi)
                    {
                        return "Hata: Seçilen Araç veya Şoför bu tarih aralığında başka bir sevkiyatta görevli.";
                    }
                }

                _context.Sevkiyatlar.Add(sevkiyat);
                _context.SaveChanges();
                return string.Empty;
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException != null ? ex.InnerException.Message : "";
                return $"Sevkiyat eklenirken hata oluştu: {ex.Message} {innerMessage}";
            }
        }

        public string Getir(int id, out Sevkiyat sevkiyat)
        {
            sevkiyat = null;
            try
            {
                sevkiyat = _context.Sevkiyatlar
                    .Include(s => s.Musteri)
                    .Include(s => s.Sofor)
                    .Include(s => s.Arac)
                    .FirstOrDefault(s => s.SevkiyatId == id);
                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Sevkiyat getirilirken hata oluştu: {ex.Message}";
            }
        }

        public string Guncelle(Sevkiyat sevkiyat)
        {
            try
            {
                // Validasyon: Tarih Kontrolü
                // Validasyon: Tarih Kontrolü
                if (sevkiyat.TahminiVaris.HasValue && sevkiyat.TahminiVaris < sevkiyat.CikisTarihi)
                {
                    return "Hata: Tahmini varış tarihi, çıkış tarihinden önce olamaz.";
                }

                // 1. Kapasite Kontrolü
                var arac = _context.Araclar.Find(sevkiyat.AracId);
                if (arac != null && sevkiyat.YukMiktariKg > arac.KapasiteKg)
                {
                    return $"Hata: Yük miktarı ({sevkiyat.YukMiktariKg} kg), aracın kapasitesini ({arac.KapasiteKg} kg) aşıyor.";
                }

                // 2. Çifte Rezervasyon Kontrolü
                if (sevkiyat.TahminiVaris.HasValue)
                {
                    var cakismaVarMi = _context.Sevkiyatlar.Any(s =>
                        (s.AracId == sevkiyat.AracId || s.SoforId == sevkiyat.SoforId) &&
                        s.SevkiyatId != sevkiyat.SevkiyatId &&
                        s.Durum != "Teslim Edildi" &&
                        s.CikisTarihi <= sevkiyat.TahminiVaris.Value &&
                        (s.TahminiVaris ?? s.CikisTarihi) >= sevkiyat.CikisTarihi
                    );

                    if (cakismaVarMi)
                    {
                        return "Hata: Seçilen Araç veya Şoför bu tarih aralığında başka bir sevkiyatta görevli.";
                    }
                }

                _context.Sevkiyatlar.Update(sevkiyat);
                _context.SaveChanges();
                return string.Empty;
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException != null ? ex.InnerException.Message : "";
                return $"Sevkiyat güncellenirken hata oluştu: {ex.Message} {innerMessage}";
            }
        }

        public string Listele(out List<Sevkiyat> sevkiyatListesi)
        {
            sevkiyatListesi = null;
            try
            {
                sevkiyatListesi = _context.Sevkiyatlar
                    .Include(s => s.Musteri)
                    .Include(s => s.Sofor)
                    .Include(s => s.Arac)
                    .ToList();
                return string.Empty;
            }
            catch (Exception ex)
            {
                sevkiyatListesi = new List<Sevkiyat>();
                return $"Sevkiyatlar listelenirken hata oluştu: {ex.Message}";
            }
        }

        public string Sil(int id)
        {
            try
            {
                var sevkiyat = _context.Sevkiyatlar.Find(id);
                if (sevkiyat != null)
                {
                    _context.Sevkiyatlar.Remove(sevkiyat);
                    _context.SaveChanges();
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Sevkiyat silinirken hata oluştu: {ex.Message}";
            }
        }
    }
}
