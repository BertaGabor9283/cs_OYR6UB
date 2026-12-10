using cs_OYR6UB.Models;

using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace FutoNaplo.Controllers
{
    public class EdzesSor
    {
        public int EdzesSk { get; set; }
        public int FutoFk { get; set; }
        public int? CipoFk { get; set; }
        public string Datum { get; set; } = "";
        public double TavolsagKm { get; set; }
        public int IdotartamMp { get; set; }
        public int? AtlagPulzus { get; set; }
        public string? Megjegyzes { get; set; }
        public List<string> Cimkek { get; set; } = new List<string>();
    }

    public class CimkeStat
    {
        public string Cimke { get; set; } = "";
        public int Darab { get; set; }
        public double OsszKm { get; set; }
    }

    public class EdzesAdat
    {
        public int FutoFk { get; set; }
        public int? CipoFk { get; set; }
        public DateTime Datum { get; set; }
        public double TavolsagKm { get; set; }
        public int IdotartamMp { get; set; }
        public int? AtlagPulzus { get; set; }
        public string? Megjegyzes { get; set; }
    }

    [Route("api/edzesek")]
    [ApiController]
    public class EdzesController : ControllerBase
    {
        private List<string> Cimkek(string? megjegyzes)
        {
            List<string> cimkek = new List<string>();
            if (megjegyzes == null)
            {
                return cimkek;
            }

            Regex regex = new Regex(@"#(\w+)");
            foreach (Match talalat in regex.Matches(megjegyzes))
            {
                string cimke = talalat.Groups[1].Value.ToLower();
                if (!cimkek.Contains(cimke))
                {
                    cimkek.Add(cimke);
                }
            }
            return cimkek;
        }

        private EdzesSor Kimenet(Edze e)
        {
            return new EdzesSor
            {
                EdzesSk = e.EdzesSk,
                FutoFk = e.FutoFk,
                CipoFk = e.CipoFk,
                Datum = e.Datum.ToString("yyyy-MM-dd"),
                TavolsagKm = e.TavolsagKm,
                IdotartamMp = e.IdotartamMp,
                AtlagPulzus = e.AtlagPulzus,
                Megjegyzes = e.Megjegyzes,
                Cimkek = Cimkek(e.Megjegyzes)
            };
        }

        [HttpGet]
        public IActionResult Lista(int futoId)
        {
            FutonaploContext context = new FutonaploContext();
            var edzesek = (from x in context.Edzes
                           where x.FutoFk == futoId
                           orderby x.Datum descending
                           select x).ToList();

            List<EdzesSor> lista = new List<EdzesSor>();
            foreach (Edze e in edzesek)
            {
                lista.Add(Kimenet(e));
            }
            return Ok(lista);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            FutonaploContext context = new FutonaploContext();
            var keresett = (from x in context.Edzes
                            where x.EdzesSk == id
                            select x).FirstOrDefault();
            if (keresett == null)
            {
                return NotFound($"Nincs #{id} azonosítóval edzés");
            }
            return Ok(Kimenet(keresett));
        }

        [HttpGet("cimkek")]
        public IActionResult CimkeStatisztika(int futoId)
        {
            FutonaploContext context = new FutonaploContext();
            var edzesek = (from x in context.Edzes
                           where x.FutoFk == futoId
                           select x).ToList();

            List<CimkeStat> stat = new List<CimkeStat>();
            foreach (Edze e in edzesek)
            {
                foreach (string cimke in Cimkek(e.Megjegyzes))
                {
                    CimkeStat? sor = (from s in stat
                                      where s.Cimke == cimke
                                      select s).FirstOrDefault();
                    if (sor == null)
                    {
                        sor = new CimkeStat { Cimke = cimke };
                        stat.Add(sor);
                    }
                    sor.Darab++;
                    sor.OsszKm += e.TavolsagKm;
                }
            }

            var rendezett = from s in stat
                            orderby s.Darab descending
                            select s;
            return Ok(rendezett.ToList());
        }

        [HttpPost]
        public IActionResult Post([FromBody] EdzesAdat adat)
        {
            FutonaploContext context = new FutonaploContext();
            Edze uj = new Edze
            {
                FutoFk = adat.FutoFk,
                CipoFk = adat.CipoFk,
                Datum = DateOnly.FromDateTime(adat.Datum),
                TavolsagKm = adat.TavolsagKm,
                IdotartamMp = adat.IdotartamMp,
                AtlagPulzus = adat.AtlagPulzus,
                Megjegyzes = adat.Megjegyzes
            };
            context.Edzes.Add(uj);
            context.SaveChanges();
            return Ok(Kimenet(uj));
        }

        [HttpPost("{id}/modosit")]
        public IActionResult Modosit(int id, [FromBody] EdzesAdat adat)
        {   
            FutonaploContext context = new FutonaploContext();
            var modositando = (from x in context.Edzes
                               where x.EdzesSk == id
                               select x).FirstOrDefault();
            if (modositando == null)
            {
                return NotFound($"Nincs #{id} azonosítóval edzés");
            }

            modositando.CipoFk = adat.CipoFk;
            modositando.Datum = DateOnly.FromDateTime(adat.Datum);
            modositando.TavolsagKm = adat.TavolsagKm;
            modositando.IdotartamMp = adat.IdotartamMp;
            modositando.AtlagPulzus = adat.AtlagPulzus;
            modositando.Megjegyzes = adat.Megjegyzes;
            context.SaveChanges();
            return Ok(Kimenet(modositando));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            FutonaploContext context = new FutonaploContext();
            var torlendo = (from x in context.Edzes
                            where x.EdzesSk == id
                            select x).FirstOrDefault();
            if (torlendo == null)
            {
                return NotFound($"Nincs #{id} azonosítóval edzés");
            }

            context.Edzes.Remove(torlendo);
            context.SaveChanges();
            return Ok();
        }
    }
}
