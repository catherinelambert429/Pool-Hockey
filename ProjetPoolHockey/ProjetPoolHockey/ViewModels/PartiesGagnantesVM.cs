namespace ProjetPoolHockey.ViewModels
{
    public class PartiesGagnantesVM
    {

        public int SeasonId { get; set; }
        public int CurrentRound { get; set; }
        public List<Round> Rounds { get; set; }
    }

    public class Round
    {
        public int RoundNumber { get; set; }
        public string RoundLabel { get; set; }
        public string RoundAbbrev { get; set; }
        public List<Series> Series { get; set; }
    }

    public class Series
    {
        public string SeriesLetter { get; set; }
        public int RoundNumber { get; set; }
        public string SeriesLabel { get; set; }
        public string SeriesLink { get; set; }
        public Team BottomSeed { get; set; }
        public Team TopSeed { get; set; }
        public int NeededToWin { get; set; }
        public int WinningTeamId { get; set; }
        public int LosingTeamId { get; set; }
    }

    public class Team
    {
        public int Id { get; set; }
        public string Abbrev { get; set; }
        public int Wins { get; set; }
        public string Logo { get; set; }
        public string DarkLogo { get; set; }
    }


}

