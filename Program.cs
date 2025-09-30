using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sporcu_takip_sistemi
{
    class Program
    {
        static void Main(string[] args)
        {
            SporcuListesi sporcuListesi = new SporcuListesi();

            string islemler = "islemler:\n" +
               "1.islem = sporcu ekle\n" +
               "2.islem = sporcu kayit sil\n" +
               "3.islem = sporcu kayit guncelle\n" +
               "4.islem = sporcu bilgilerini goster\n" +
               "5.islemleri goster\n" +
               "q.islem = sistemden cikis yap";

            Console.WriteLine("******************************");
            Console.WriteLine(islemler);
            Console.WriteLine("******************************");
            Console.WriteLine("sporcu takip sistemine hosgeldiniz...");
            
            while (true)
            {
                Console.WriteLine("lutfen bir islem seciniz:");
                string islem = Console.ReadLine();
                if (islem == "q")
                {
                    Console.WriteLine("sporcu takip sisteminden cikis yapiliyor...");
                    break;
                }
                else if (islem == "1")
                {
                    Console.WriteLine("sporcu ismi giriniz:");
                    string ad = Console.ReadLine();
                    Console.WriteLine("sporcu soyismi giriniz:");
                    string soyad = Console.ReadLine();
                    Console.WriteLine("sporcu telefon numarasi giriniz:");
                    double tl_No = Convert.ToDouble(Console.ReadLine());
                    if (tl_No < 1000000000 || tl_No > 9999999999)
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

                    Console.WriteLine("sporcu baslama tarihi giriniz(gg/aa/yy):");
                    Console.Write("gun: ");
                    int gun =int.Parse(Console.ReadLine());
                    Console.Write("ay: ");
                    int ay = int.Parse(Console.ReadLine());
                    Console.Write("yil: ");
                    int yil =int.Parse(Console.ReadLine());
                    DateTime baslama_tarihi = new DateTime(yil,ay,gun);

                    Console.WriteLine("sporcu cikis tarihi giriniz(gg/aa/yy):");
                    Console.Write("gun: ");
                    int Cgun = int.Parse(Console.ReadLine());
                    Console.Write("ay: ");
                    int Cay = int.Parse(Console.ReadLine());
                    Console.Write("yil: ");
                    int Cyil = int.Parse(Console.ReadLine());
                    DateTime Cikis_Tarihi = new DateTime(Cyil, Cay, Cgun);

                    sporcuListesi.sporcuekle(new SporcuBilgiler(ad, soyad, tl_No, baslama_tarihi, Cikis_Tarihi));
                    Console.WriteLine("sporcu basariyla eklendi...");

                }
                else if (islem == "2")
                {
                    Console.WriteLine("silmek istediginiz sporcu ismini giriniz:");
                    string isim = Console.ReadLine();
                    Console.WriteLine("silmek istediginiz sporcu soyismini giriniz:");
                    string soyisim = Console.ReadLine();
                    sporcuListesi.sporcusil(isim, soyisim);

                }
                else if (islem == "3") 
                { 
                    Console.WriteLine("guncellemek istediginiz sporcu ismini giriniz:");
                    string isim = Console.ReadLine();
                    Console.WriteLine("guncellemek istediginiz sporcu soyismini giriniz:");
                    string soyisim = Console.ReadLine();
                    sporcuListesi.Sporcuguncelle(isim, soyisim);
                    Console.WriteLine("sporcu bilgileri guncellendi...");


                }
                else if (islem == "4")
                {
                    sporcuListesi.ToString();
                }
                else if (islem == "5")
                {
                    Console.WriteLine(islemler);
                }
                else
                {
                    Console.WriteLine("gecersiz islem girdiniz, lutfen tekrar deneyiniz.");
                }
            }
        }

    }
}
