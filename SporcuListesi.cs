using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sporcu_takip_sistemi
{
    public class SporcuListesi
    {
        List<string> liste = new List<string>();
        public void sporcuekle(SporcuBilgiler sporcu)
        {
            liste.Add("sporcu adi: " + sporcu.getAd()
                + "\nsporcu soyadi: " + sporcu.getSoyad() 
                + "\nsporcu telefon numarasi: " + sporcu.getTl_No() 
                + "\nsporcu baslama tarihi: " + sporcu.getBaslama_Tarih() +
                "\nsporcu cikis tarihi: " + sporcu.getCikis_Tarih());
        }
        public void sporcusil(string isim,string soyisim)
        {
            if(liste.Count == 0)
            {
                Console.WriteLine("sporcu listesi bos");
            }
            else
            {
                foreach (var item in liste)
                {
                    if (item.Contains(isim) && item.Contains(soyisim))
                    {
                        liste.Remove(item);
                        Console.WriteLine("sporcu kaydi silindi");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("boyle bir sporcu bulunamadi.");
                        break;
                    }
                }
            }
        }
        public void Sporcuguncelle(string isim,string soyisim)
        {
            
            var index =liste.FindIndex(x => x.Contains(isim) && x.Contains(soyisim));
            liste.RemoveAt(index);
            Console.WriteLine("sporcu bilgilerini guncellemek icin lutfen yeni bilgileri giriniz.");
            Console.WriteLine("sporcu adi giriniz:");
            string ad = Console.ReadLine();
            Console.WriteLine("sporcu soyadi giriniz:");
            string soyad = Console.ReadLine();
            Console.WriteLine("sporcu telefon numarasi giriniz:");
            double tl_No=Convert.ToDouble(Console.ReadLine());
            if (tl_No < 1000000000 || tl_No > 9999999999)
            {
                while (true)
                {
                    Console.WriteLine("gecersiz telefon numarasi girdiniz. lutfen 10 haneli bir numara giriniz.");
                    while (true)
                    {
                        Console.WriteLine("sporcu telefon numarasi giriniz:");
                        double tl_No2 = Convert.ToDouble(Console.ReadLine());
                        if (tl_No2 < 1000000000 || tl_No2 > 9999999999)
                        {
                            Console.WriteLine("gecersiz telefon numarasi girdiniz. lutfen 10 haneli bir numara giriniz.");

                        }
                        else
                        {
                            tl_No = tl_No2;
                            break;
                        }
                    }

                }
            }
            Console.WriteLine("sporcu baslama tarihi giriniz(gg/aa/yy):");
            Console.Write("gun: ");
            int gun = int.Parse(Console.ReadLine());
            Console.Write("ay: ");
            int ay = int.Parse(Console.ReadLine());
            Console.Write("yil: ");
            int yil = int.Parse(Console.ReadLine());
            DateTime baslama_tarihi = new DateTime(yil, ay, gun);
            Console.WriteLine("sporcu cikis tarihi giriniz(gg/aa/yy):");
            Console.Write("gun: ");
            int Cgun = int.Parse(Console.ReadLine());
            Console.Write("ay: ");
            int Cay = int.Parse(Console.ReadLine());
            Console.Write("yil: ");
            int Cyil = int.Parse(Console.ReadLine());
            DateTime Cikis_Tarihi = new DateTime(Cyil, Cay, Cgun);
            liste.Insert(index, "sporcu adi: " + ad
                + "\nsporcu soyadi: " + soyad
                + "\nsporcu telefon numarasi: " + tl_No
                + "\nsporcu baslama tarihi: " + baslama_tarihi +
                "\nsporcu cikis tarihi: " + Cikis_Tarihi);

        }
        public void ToString()
        {
            foreach (var item in liste)
            {
                Console.WriteLine("-------------------");
                Console.WriteLine(item);
                
            }
        }

    }
}
