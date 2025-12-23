namespace TourismeApp.Services
{
    public static class PrixCalculator
    {
        public static decimal CalculerPrixTotal(
            decimal prixParJour,
            int nombrePersonnes,
            DateTime dateDebut,
            DateTime dateFin)
        {
            var duree = (dateFin - dateDebut).Days;

            if (duree <= 0 || nombrePersonnes <= 0)
                return 0;

            var prixBrut = prixParJour * duree * nombrePersonnes;

            if (duree > 5)
            {
                prixBrut *= 0.90m;
            }

            return Math.Round(prixBrut, 2);
        }
    }
}
