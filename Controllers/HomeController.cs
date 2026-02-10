using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BankaDeneme.Models;

namespace BankaDeneme.Controllers;


public class HomeController : Controller
{
    [HttpGet]
    public IActionResult ParaCek()
    {

        return View();

    }

    //api ile .net para çekerken kasasındaki değerlere göre bakot seçecek en optimal algoritma.
    //api atm para çek istek  api atm kasasını kontorl eder eğer varsa 
    //minimum para ve en optimal

    //jvt - atuchentection -


    [HttpPost]
    public IActionResult ParaCek(int cekilecekTutar)
    {

        AtmService service = new();
        List<Bankot> sonuc = service.Hesapla(cekilecekTutar);

        if (sonuc == null)
        {
            return View("YetersizBakiye");
        }
        return View(sonuc);
    }


    [HttpGet]
    public IActionResult ParaCekAlgoritma2()
    {

        return View();
    }

    [HttpPost]
    public IActionResult ParaCekAlgoritma2(int cekilecekTutar)
    {
        AtmServiceAlgoritma2 service = new();
        List<Bankot> sonuc = service.Hesapla(cekilecekTutar);

        return View(sonuc);
    }



}
