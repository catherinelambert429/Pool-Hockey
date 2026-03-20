using ProjetPoolHockey.Models;

namespace ProjetPoolHockey.ViewModels
{
    public class SeriesVM
    {
        public BracketSeriesVM AssOuest_SecCentrale_Serie1 { get; set; }
        public BracketSeriesVM AssOuest_SecCentrale_Serie2 { get; set; }
        public BracketSeriesVM AssOuest_SecPacifique_Serie1 { get; set; }
        public BracketSeriesVM AssOuest_SecPacifique_Serie2 { get; set; }
        public BracketSeriesVM AssEst_SecAtlantique_Serie1 { get; set; }
        public BracketSeriesVM AssEst_SecAtlantique_Serie2 { get; set; }
        public BracketSeriesVM AssEst_SecMetropolitaine_Serie1 { get; set; }
        public BracketSeriesVM AssEst_SecMetropolitaine_Serie2 { get; set; }

        public BracketSeriesVM AssOuest_SecCentrale_Gagnants { get; set; }
        public BracketSeriesVM AssOuest_SecPacifique_Gagnants { get; set; }
        public BracketSeriesVM AssEst_SecAtlantique_Gagnants { get; set; }
        public BracketSeriesVM AssEst_SecMetropolitaine_Gagnants{ get; set; }

        public BracketSeriesVM SerieDemiFinaleOuest { get; set; }
        public BracketSeriesVM SerieDemiFinalEst { get; set; }

        public BracketSeriesVM BracketSerieFinal { get; set; }

        public class BracketSeriesVM
        {
            public BracketSeriesVM (SerieEquipes serieEquipes)
            {
                Equipe1_Id = serieEquipes.Equipe1Id;
                Equipe1_Logo = serieEquipes.Equipe1.Logo;
                Equipe1_Score = serieEquipes.Equipe1_Score;

                Equipe2_Id = serieEquipes.Equipe2Id;
                Equipe2_Logo = serieEquipes.Equipe2.Logo;
                Equipe2_Score = serieEquipes.Equipe2_Score;
            }

            public int Equipe1_Id { get; set; }
            public string Equipe1_Logo { get; set; }
            public int Equipe1_Score { get; set; }

            public int Equipe2_Id { get; set; }
            public string Equipe2_Logo { get; set; }
            public int Equipe2_Score { get; set; }
        }
        public List<Equipe>? SerieFinal { get; set; }

        public List<SerieEquipes>? listScoreParSerie { get; set; } = null!;
    }
}
