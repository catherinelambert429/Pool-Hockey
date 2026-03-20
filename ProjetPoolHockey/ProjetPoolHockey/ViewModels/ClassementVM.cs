using ProjetPoolHockey.Models;
using ProjetPoolHockey.Utility;

namespace ProjetPoolHockey.ViewModels
{
    public class ClassementVM
    {
        public ClassementVM()
        {
            ListeChoixVM = new List<ChoixVM>();
        }
        public string PseudoParticipant { get; set; }

        public List<ChoixVM> ListeChoixVM { get; set; }

        public PartiesGagnantesVM partiesGagnantesVM { get; set; }

        public int PredictionsBonnes1reRde { get; set; } = 0;

        public int PredictionsFausses1reRde { get; set; } = 0;

        public int PointsAccumules1reRde { get; set; } = 0;

        public int PointsPerdus1reRde { get; set; } = 0;

        public int PredictionsBonnes2reRde { get; set; } = 0;

        public int PredictionsFausses2reRde { get; set; } = 0;

        public int PointsAccumules2reRde { get; set; } = 0;

        public int PointsPerdus2reRde { get; set; } = 0;

        public int PredictionsBonnes3reRde { get; set; } = 0;

        public int PredictionsFausses3reRde { get; set; } = 0;

        public int PointsAccumules3reRde { get; set; } = 0;

        public int PointsPerdus3reRde { get; set; } = 0;

        public int PredictionsBonnes4reRde { get; set; } = 0;

        public int PredictionsFausses4reRde { get; set; } = 0;

        public int PointsAccumules4reRde { get; set; } = 0;

        public int PointsPerdus4reRde { get; set; } = 0;

        public int PointsRdeEnCours { get; set; } = 0;

        public int PointsEnJeu { get; set; } = 0;

        public int PredictionsBonnesTotal
        {
            get
            {
                return PredictionsBonnes1reRde +
                        PredictionsBonnes2reRde +
                        PredictionsBonnes3reRde +
                        PredictionsBonnes4reRde;
            }
            private set { }
        }

        public int PredictionsFaussesTotal
        {
            get
            {
                return PredictionsFausses1reRde +
                        PredictionsFausses2reRde +
                        PredictionsFausses3reRde +
                        PredictionsFausses4reRde;
            }
            private set { }
        }

        public int PointsAccumulesTotal
        {
            get
            {
                return PointsAccumules1reRde +
                        PointsAccumules2reRde +
                        PointsAccumules3reRde +
                        PointsAccumules4reRde;
            }
            private set { }
        }

        public int PointsPerdusTotal
        {
            get
            {
                return PointsPerdus1reRde +
                        PointsPerdus2reRde +
                        PointsPerdus3reRde +
                        PointsPerdus4reRde;
            }
            private set { }
        }

        public int PointsPotentiels
        {
            get { return AppConstants.PointageMax - PointsPerdusTotal; }
            private set { }
        }

        public class ChoixVM()
        {
             public Choix choix { get; set; }

            public bool EnTrainDePerdre { get; set; }

            public Statut statutSerie { get; set; }
        }
      

         
    }
}
