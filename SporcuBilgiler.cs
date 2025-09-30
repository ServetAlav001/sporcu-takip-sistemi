using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sporcu_takip_sistemi
{
    public class SporcuBilgiler
    {
        private string ad;
        private string soyad;
        private double tl_No;
        private DateTime Baslama_Tarih;
        private DateTime Cikis_Tarih;

        public SporcuBilgiler(string ad, string soyad, double tl_No, DateTime baslama_Tarih, DateTime cikis_Tarih)
        {
            this.ad = ad;
            this.soyad = soyad;
            this.tl_No = tl_No;
            Baslama_Tarih = baslama_Tarih;
            Cikis_Tarih = cikis_Tarih;
        }

        public void setAd(string ad)
        {
            this.ad = ad;
        }
        public string getAd()
        {
            return ad;
        }
        public void setSoyad(string soyad)
        {
            this.soyad = soyad;
        }
        public string getSoyad()
        {
            return soyad;
        }
        public void setTl_No(double tl_No)
        {
            this.tl_No = tl_No;
        }
        public double getTl_No()
        {
            return tl_No;
        }
        public void setBaslama_Tarih(DateTime baslama_Tarih)
        {
            Baslama_Tarih = baslama_Tarih;
        }
        public DateTime getBaslama_Tarih()
        {
            return Baslama_Tarih;
        }
        public void setCıkıs_Tarih(DateTime cikis_Tarih)
        {
            Cikis_Tarih = cikis_Tarih;
        }
        public DateTime getCikis_Tarih()
        {
            return Cikis_Tarih;
        }

    }

}
