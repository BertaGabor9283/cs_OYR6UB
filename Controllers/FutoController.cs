using cs_OYR6UB.Algoritmus;
using cs_OYR6UB.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;

namespace FutoNaplo.Controllers
{
    public class Versenyido
    {
        public string Nev { get; set; } = "";
        public double Km { get; set; }
        public int Mp { get; set; }
    }

    public class NevValtoztatas
    {
        public string Nev { get; set; } = "";
    }

    [Route("api/futok")]
    [ApiController]
    public class FutoController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            FutonaploContext context = new FutonaploContext();
            return Ok(context.Futos.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            FutonaploContext context = new FutonaploContext();
            var futo = (from x in context.Futos
                        where x.FutoSk == id
                        select x).FirstOrDefault();
            if (futo == null)
            {
                return NotFound($"Nincs #{id} azonosítóval futó");
            }

            var cipok = from c in context.Cipos
                        where c.FutoFk == id
                        select new
                        {
                            c.CipoSk,
                            c.Marka,
                            c.Modell,
                            c.MaxKm,
                            FutottKm = (from e in context.Edzes
                                        where e.CipoFk == c.CipoSk
                                        select e.TavolsagKm).Sum()
                        };

            int edzesSzam = (from e in context.Edzes
                             where e.FutoFk == id
                             select e).Count();
            double osszKm = (from e in context.Edzes
                             where e.FutoFk == id
                             select e.TavolsagKm).Sum();

            return Ok(new
            {
                futo.FutoSk,
                futo.Nev,
                futo.Email,
                futo.SzuletesiEv,
                futo.MaxPulzus,
                futo.Varos,
                EdzesSzam = edzesSzam,
                OsszKm = osszKm,
                Cipok = cipok.ToList(),
                Elorejelzes = Elorejelzes(context, id)
            });
        }

        private object? Elorejelzes(FutonaploContext context, int futoId)
        {
            var edzesek = (from e in context.Edzes
                           where e.FutoFk == futoId && e.TavolsagKm >= 3
                           select e).ToList();
            if (edzesek.Count == 0)
            {
                return null;
            }

            Edze legjobb = edzesek[0];
            foreach (Edze e in edzesek)
            {
                if (e.IdotartamMp / e.TavolsagKm < legjobb.IdotartamMp / legjobb.TavolsagKm)
                {
                    legjobb = e;
                }
            }

            double km = (double)legjobb.TavolsagKm;
            int mp = legjobb.IdotartamMp;

            List<Versenyido> idok = new List<Versenyido>();
            idok.Add(new Versenyido { Nev = "5 km", Km = 5, Mp = FutasKalkulator.RiegelIdo(km, mp, 5) });
            idok.Add(new Versenyido { Nev = "10 km", Km = 10, Mp = FutasKalkulator.RiegelIdo(km, mp, 10) });
            idok.Add(new Versenyido { Nev = "Félmaraton", Km = 21.0975, Mp = FutasKalkulator.RiegelIdo(km, mp, 21.0975) });
            idok.Add(new Versenyido { Nev = "Maraton", Km = 42.195, Mp = FutasKalkulator.RiegelIdo(km, mp, 42.195) });

            return new
            {
                AlapTav = legjobb.TavolsagKm,
                AlapMp = mp,
                Idok = idok
            };
        }

        [HttpPost("{id}/nev")]
        public IActionResult Atnevez(int id, [FromBody] NevValtoztatas adat)
        {
            FutonaploContext context = new FutonaploContext();
            var futo = (from x in context.Futos
                        where x.FutoSk == id
                        select x).FirstOrDefault();
            if (futo == null)
            {
                return NotFound($"Nincs #{id} azonosítóval futó");
            }

            futo.Nev = adat.Nev;
            context.SaveChanges();
            return Ok();

            
           
        }
    }
}
