namespace cs_OYR6UB.Algoritmus
{
    public static class FutasKalkulator
    {
        // Riegel-formula: T2 = T1 · (D2 / D1)^1,06 – becsült idő (mp) a céltávra
        public static int RiegelIdo(double ismertKm, int ismertMp, double celKm)
        {
            return (int)Math.Round(ismertMp * Math.Pow(celKm / ismertKm, 1.06));
        }
    }
}
