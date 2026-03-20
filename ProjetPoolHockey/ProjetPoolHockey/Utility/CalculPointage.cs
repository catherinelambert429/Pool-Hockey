using ProjetPoolHockey.Models;
using ProjetPoolHockey.ViewModels;

namespace ProjetPoolHockey.Utility
{
    public static class CalculPointage
    {
        public static ClassementVM CalculerResultatsRonde(ClassementVM classementVM, Participant participant, List<Serie> series, int numeroRonde)
        {
            var seriesRonde = series.Where(s => s.Ronde.Numero == numeroRonde).ToList();
            var predictionsRonde = participant.Predictions.Where(p => seriesRonde.Contains(p.Serie)).ToList();

            foreach (Prediction prediction in predictionsRonde)
            {
                UpdateClassement(classementVM, numeroRonde, prediction);
            }

            return classementVM;
        }

        private static void UpdateClassement(ClassementVM classementVM, int numeroRonde, Prediction prediction)
        {
            switch (numeroRonde)
            {
                case 1:
                    if (prediction.Choix.EstBon && prediction.Serie.Statut == Utility.Statut.Fini)
                    {
                        classementVM.PredictionsBonnes1reRde++;
                        classementVM.PointsAccumules1reRde += prediction.Choix.Point;
                    }
                    else if(!prediction.Choix.EstBon && prediction.Serie.Statut == Utility.Statut.Fini)
                    {
                        classementVM.PredictionsFausses1reRde++;
                        classementVM.PointsPerdus1reRde += prediction.Choix.Point;
                    }
                    break;
                case 2:
                    if (prediction.Choix.EstBon && prediction.Serie.Statut == Utility.Statut.Fini)
                    {
                        classementVM.PredictionsBonnes2reRde++;
                        classementVM.PointsAccumules2reRde += prediction.Choix.Point;
                    }
                    else if (!prediction.Choix.EstBon && prediction.Serie.Statut == Utility.Statut.Fini)
                    {
                        classementVM.PredictionsFausses2reRde++;
                        classementVM.PointsPerdus2reRde += prediction.Choix.Point;
                    }
                    break;
                case 3:
                    if (prediction.Choix.EstBon && prediction.Serie.Statut == Utility.Statut.Fini)
                    {
                        classementVM.PredictionsBonnes3reRde++;
                        classementVM.PointsAccumules3reRde += prediction.Choix.Point;
                    }
                    else if (!prediction.Choix.EstBon && prediction.Serie.Statut == Utility.Statut.Fini)
                    {
                        classementVM.PredictionsFausses3reRde++;
                        classementVM.PointsPerdus3reRde += prediction.Choix.Point;
                    }
                    break;
                case 4:
                    if (prediction.Choix.EstBon && prediction.Serie.Statut == Utility.Statut.Fini)
                    {
                        classementVM.PredictionsBonnes4reRde++;
                        classementVM.PointsAccumules4reRde += prediction.Choix.Point;
                    }
                    else if (!prediction.Choix.EstBon && prediction.Serie.Statut == Utility.Statut.Fini)
                    {
                        classementVM.PredictionsFausses4reRde++;
                        classementVM.PointsPerdus4reRde += prediction.Choix.Point;
                    }
                    break;
            }
        }

        public static ClassementVM CalculerPoints(ClassementVM classementVM, Participant participant)
        {
            foreach (Prediction prediction in participant.Predictions)
            {
                if (prediction.Serie.Ronde.Statut == Statut.EnCours)
                {
                    classementVM.PointsRdeEnCours += prediction.Choix.Point;
                }
                if (prediction.Serie.Statut == Utility.Statut.EnCours)
                {
                    classementVM.PointsEnJeu += prediction.Choix.Point;
                }
            }

            return classementVM;
        }
    }
}
