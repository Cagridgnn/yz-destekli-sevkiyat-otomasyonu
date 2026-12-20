using Lojistik.Entities;
using System.Collections.Generic;

namespace Lojistik.Interface
{
    public interface IAracService
    {
        string Ekle(Arac arac);
        string Guncelle(Arac arac);
        string Sil(int id);
        string Listele(out List<Arac> aracListesi);
        string Getir(int id, out Arac arac);
    }

    public interface ISoforService
    {
        string Ekle(Sofor sofor);
        string Guncelle(Sofor sofor);
        string Sil(int id);
        string Listele(out List<Sofor> soforListesi);
        string Getir(int id, out Sofor sofor);
    }

    public interface IMusteriService
    {
        string Ekle(Musteri musteri);
        string Guncelle(Musteri musteri);
        string Sil(int id);
        string Listele(out List<Musteri> musteriListesi);
        string Getir(int id, out Musteri musteri);
    }

    public interface ISevkiyatService
    {
        string Ekle(Sevkiyat sevkiyat);
        string Guncelle(Sevkiyat sevkiyat);
        string Sil(int id);
        string Listele(out List<Sevkiyat> sevkiyatListesi);
        string Getir(int id, out Sevkiyat sevkiyat);
    }
}
