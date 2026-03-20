using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Moq;
using ProjetPoolHockey.Data;
using ProjetPoolHockey.Models;
using ProjetPoolHockey.Services.IServices;
using ProjetPoolHockey.Utility;
using ProjetPoolHockey.ViewModels;

namespace TestProjetPoolHockey
{
    public class EquipeServiceTests
    {
        private readonly ProjetPoolHockeyContext _mockContext;
        private readonly DbContextOptions<ProjetPoolHockeyContext> _options;
        private readonly Mock<DbSet<Equipe>> _mockDbSet;
        private readonly Mock<HttpClient> _mockHttpClient;
        private readonly EquipeService _serviceEquipe;

        public EquipeServiceTests()
        {
            // Configurer une base de données en mémoire
            _options = new DbContextOptionsBuilder<ProjetPoolHockeyContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;

            _mockContext = new ProjetPoolHockeyContext(_options);
            _mockHttpClient = new Mock<HttpClient>();

            // Insérer des données fictives dans la base de données
            _mockContext.Equipes.Add(new Equipe { Id = 1, Nom = "Equipe Centrale 1", AbreviationNom = "EC1", Logo = "LogoCentr1", Association = "Ouest", Section = "Centrale" });
            _mockContext.Equipes.Add(new Equipe { Id = 2, Nom = "Equipe Centrale 2", AbreviationNom = "EC2", Logo = "LogoCentr2", Association = "Ouest", Section = "Centrale" });
            _mockContext.Equipes.Add(new Equipe { Id = 3, Nom = "Equipe Pacifique 1", AbreviationNom = "EP1", Logo = "LogoPaci1", Association = "Ouest", Section = "Pacifique" });
            _mockContext.Equipes.Add(new Equipe { Id = 4, Nom = "Equipe Pacifique 2", AbreviationNom = "EP2", Logo = "LogoPaci2", Association = "Ouest", Section = "Pacifique" });
            _mockContext.Equipes.Add(new Equipe { Id = 5, Nom = "Equipe Atlantique 1", AbreviationNom = "EA1", Logo = "LogoAtlan1", Association = "Est", Section = "Atlantique" });
            _mockContext.Equipes.Add(new Equipe { Id = 6, Nom = "Equipe Atlantique 2", AbreviationNom = "EA2", Logo = "LogoAtlan2", Association = "Est", Section = "Atlantique" });
            _mockContext.Equipes.Add(new Equipe { Id = 7, Nom = "Equipe Métropolitaine 1", AbreviationNom = "EM1", Logo = "LogoMetro1", Association = "Est", Section = "Métropolitaine" });
            _mockContext.Equipes.Add(new Equipe { Id = 8, Nom = "Equipe Métropolitaine 2", AbreviationNom = "EM2", Logo = "LogoMetro2", Association = "Est", Section = "Métropolitaine" });
            _mockContext.SaveChanges();

            _serviceEquipe = new EquipeService(_mockContext, _mockHttpClient.Object);
        }


        [Fact]
        public async Task GetSeriesAsync_ReturnsCorrectSeriesVM()
        {
            // Arrange
            
            // Créer des séries et les associer à des équipes
            var ronde = new Ronde() { Id = 1, Numero = 1, SaisonId = 1, Statut = Statut.EnCours };
            _mockContext.Rondes.Add(ronde);

            List<Serie> serieList = new List<Serie>
            {
                new Serie { Id = 1, Statut = Statut.EnCours, RondeId = 1 },
                new Serie { Id = 2, Statut = Statut.EnCours, RondeId = 1 },
                new Serie { Id = 3, Statut = Statut.EnCours, RondeId = 1 },
                new Serie { Id = 4, Statut = Statut.EnCours, RondeId = 1 },
                new Serie { Id = 5, Statut = Statut.EnCours, RondeId = 1 },
                new Serie { Id = 6, Statut = Statut.EnCours, RondeId = 1 },
                new Serie { Id = 7, Statut = Statut.EnCours, RondeId = 1 },
                new Serie { Id = 8, Statut = Statut.EnCours, RondeId = 1 }
            };

            _mockContext.Series.AddRange(serieList);

            // Créer des séries d'affrontement entre les équipes
            List<SerieEquipes> serieEquipesList = new List<SerieEquipes>
            {
                new SerieEquipes { SerieId = 1, Equipe1Id = 1, Equipe2Id = 2, Equipe1_Score = 3, Equipe2_Score = 2 },
                new SerieEquipes { SerieId = 2, Equipe1Id = 1, Equipe2Id = 2, Equipe1_Score = 4, Equipe2_Score = 1 },
                new SerieEquipes { SerieId = 3, Equipe1Id = 3, Equipe2Id = 4, Equipe1_Score = 2, Equipe2_Score = 3 },
                new SerieEquipes { SerieId = 4, Equipe1Id = 4, Equipe2Id = 4, Equipe1_Score = 5, Equipe2_Score = 4 },
                new SerieEquipes { SerieId = 5, Equipe1Id = 5, Equipe2Id = 6, Equipe1_Score = 2, Equipe2_Score = 3 },
                new SerieEquipes { SerieId = 6, Equipe1Id = 5, Equipe2Id = 6, Equipe1_Score = 3, Equipe2_Score = 2 },
                new SerieEquipes { SerieId = 7, Equipe1Id = 7, Equipe2Id = 8, Equipe1_Score = 4, Equipe2_Score = 3 },
                new SerieEquipes { SerieId = 8, Equipe1Id = 7, Equipe2Id = 8, Equipe1_Score = 3, Equipe2_Score = 2 }
            };

            _mockContext.SerieEquipes.AddRange(serieEquipesList);

            _mockContext.SaveChanges();

            // Créer l'instance du service avec le contexte en mémoire
            var equipeService = _serviceEquipe;

            // Act
            SeriesVM result = await equipeService.GetSeriesAsync();

            // Assert
            Assert.NotNull(result);

            // Vérifie que les séries sont correctement remplis dans la ViewModel
            Assert.NotNull(result.AssOuest_SecCentrale_Serie1);
            Assert.Equal(1, result.AssOuest_SecCentrale_Serie1.Equipe1_Id);
            Assert.Equal("LogoCentr1", result.AssOuest_SecCentrale_Serie1.Equipe1_Logo);
            Assert.Equal(3, result.AssOuest_SecCentrale_Serie1.Equipe1_Score);
            Assert.Equal(2, result.AssOuest_SecCentrale_Serie1.Equipe2_Score);

            Assert.NotNull(result.AssEst_SecAtlantique_Serie1);
            Assert.Equal(5, result.AssEst_SecAtlantique_Serie1.Equipe1_Id);
            Assert.Equal("LogoAtlan1", result.AssEst_SecAtlantique_Serie1.Equipe1_Logo);
            Assert.Equal(2, result.AssEst_SecAtlantique_Serie1.Equipe1_Score);
            Assert.Equal(3, result.AssEst_SecAtlantique_Serie1.Equipe2_Score);
        }


        [Fact]
        public async Task GetEquipes_ShouldReturnEquipes_ForOuest()
        {
            // Arrange
            // Act
            var result = await _serviceEquipe.GetEquipes("Ouest");

            // Assert
            var selectList = Assert.IsType<SelectList>(result);
            Assert.Equal(4, selectList.Count());
            Assert.Contains(selectList, item => item.Text == "Equipe Centrale 1");
            Assert.Contains(selectList, item => item.Text == "Equipe Pacifique 2");
        }

        [Fact]
        public async Task GetEquipes_ShouldReturnEquipes_ForEst()
        {
            // Arrange
            // Act
            var result = await _serviceEquipe.GetEquipes("Est");

            // Assert
            var selectList = Assert.IsType<SelectList>(result);
            Assert.Equal(4, selectList.Count());
            Assert.Contains(selectList, item => item.Text == "Equipe Atlantique 1");
            Assert.Contains(selectList, item => item.Text == "Equipe Métropolitaine 2");
        }

        [Fact]
        public async Task GetEquipes_ShouldReturnEmptyList_ForNullAssociation()
        {
            // Arrange

            // Act
            var result = await _serviceEquipe.GetEquipes(null);

            // Assert
            var selectList = Assert.IsType<SelectList>(result);
            Assert.Empty(selectList.Items);
        }

        // Méthode utilitaire pour mocker un DbSet
        private Mock<DbSet<T>> MockDbSet<T>(List<T> data) where T : class
        {
            var mockDbSet = new Mock<DbSet<T>>();
            var queryable = data.AsQueryable();

            mockDbSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(queryable.Provider);
            mockDbSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(queryable.Expression);
            mockDbSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
            mockDbSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(queryable.GetEnumerator());

            return mockDbSet;
        }
    }
}
