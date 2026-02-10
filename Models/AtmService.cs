using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BankaDeneme.Models
{
    public class AtmService
    {
        List<Bankot> VarolanBankotListesi = new();

        public List<Bankot> Hesapla(int CekilecekTutar)
        {

            List<Bankot> musteriyeVerilecekBankotlar = new();


            VarolanBankotListesi.Add(new Bankot() { Tutar = 5, Adet = 5 });
            VarolanBankotListesi.Add(new Bankot() { Tutar = 10, Adet = 5 });
            VarolanBankotListesi.Add(new Bankot() { Tutar = 20, Adet = 5 });
            VarolanBankotListesi.Add(new Bankot() { Tutar = 50, Adet = 5 });
            VarolanBankotListesi.Add(new Bankot() { Tutar = 100, Adet = 5 });
            VarolanBankotListesi.Add(new Bankot() { Tutar = 200, Adet = 5 });
            VarolanBankotListesi.Reverse();

            int bankaKasadaBulunanTotalTutar = VarolanBankotListesi.Sum(x => x.Adet * x.Tutar);
            int bankaKasadaBulunanAdetPara = VarolanBankotListesi.Sum(x => x.Tutar);

            if (bankaKasadaBulunanTotalTutar < CekilecekTutar)
            {
                return null;                
            }
            else if (bankaKasadaBulunanTotalTutar >= CekilecekTutar)
            {
                int kacKere = (CekilecekTutar / bankaKasadaBulunanAdetPara);

                int ayriOdenecekKalan = (CekilecekTutar - (kacKere * bankaKasadaBulunanAdetPara));


                foreach (Bankot bankot in VarolanBankotListesi)
                {
                    int toplamAdet = kacKere;

                    while (ayriOdenecekKalan >= bankot.Tutar)
                    {
                        ayriOdenecekKalan = (ayriOdenecekKalan - bankot.Tutar);
                        toplamAdet++;

                    }

                    if (toplamAdet > 0)
                    {   //Aşşağıda her seferinde yeni bir liste mi döndürüyoruz var olan listenin üzerine mi yazıyor? 
                        musteriyeVerilecekBankotlar.Add(new Bankot { Tutar = bankot.Tutar, Adet = toplamAdet });
                        
                        
                    }
                    Console.WriteLine(bankot + " dan " + toplamAdet + "adet");

                }

            }

            return musteriyeVerilecekBankotlar;
        }



    }

}