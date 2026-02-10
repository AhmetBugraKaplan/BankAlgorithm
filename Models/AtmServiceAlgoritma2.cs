using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BankaDeneme.Models
{
    public class AtmServiceAlgoritma2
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

                foreach (Bankot bankot in VarolanBankotListesi)
                {
                    int musteriyeVerilecekBankotAdet = 0;

                    if (bankot.Tutar <= CekilecekTutar)
                    {
                        int kac_kere = CekilecekTutar / bankot.Tutar;
                        int kalan = (CekilecekTutar - ((kac_kere) * bankot.Tutar));
                        CekilecekTutar = kalan;
                        musteriyeVerilecekBankotAdet = kac_kere;
                    }

                    if (musteriyeVerilecekBankotAdet > 0)
                    {
                        musteriyeVerilecekBankotlar.Add(new Bankot { Tutar = bankot.Tutar, Adet = musteriyeVerilecekBankotAdet });
                    }

                }
            }
            return musteriyeVerilecekBankotlar;
        }
    }
}
