using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BankaDeneme.Controllers
{
    public class GirisController : Controller
    {

       [HttpGet]
       public IActionResult AlgoritmaSec()
        {

            return View();
        }



    }
}