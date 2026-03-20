using Moq;
using ProjetPoolHockey.Controllers;
using ProjetPoolHockey.Data;
using ProjetPoolHockey.Services.IServices;
using ProjetPoolHockey.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace TestProjetPoolHockey
{
    public class ParticipantControllerTests
    {

        private readonly Mock<IParticipantService> _mockServiceParticipant;
        private readonly Mock<HttpClient> _mockHttpClient;
        private readonly ParticipantController _controller;


        public ParticipantControllerTests()
        {
            _mockServiceParticipant = new Mock<IParticipantService>();
            _mockHttpClient = new Mock<HttpClient>();
            _controller = new ParticipantController(_mockServiceParticipant.Object, _mockHttpClient.Object);
        }

        [Fact]
        public async Task GetApiDataAsync_ReturnsData_WhenApiResponseIsSuccess()
        {
            // Arrange

            var mockResponse = new HttpResponseMessage(HttpStatusCode.OK);

            PartiesGagnantesVM partiesgagnantesVM = new PartiesGagnantesVM
            {
                CurrentRound = 1,
                SeasonId = 1,
                Rounds = new List<Round>
                 {
                   new Round {RoundNumber=1},
                   new Round {RoundNumber=2},
                   new Round {RoundNumber=3},
                   new Round {RoundNumber=4},
                }
            };

            // Act
            _mockServiceParticipant.Setup(r => r.ObtenirResultatsPartiesAsync()).ReturnsAsync(partiesgagnantesVM);
            PartiesGagnantesVM result = await _mockServiceParticipant.Object.ObtenirResultatsPartiesAsync();

           

            // Assert
            Assert.Equal(partiesgagnantesVM.CurrentRound, result.CurrentRound);
            Assert.Equal(partiesgagnantesVM.SeasonId, result.SeasonId);
            Assert.Equal(partiesgagnantesVM.Rounds.Count, result.Rounds.Count);
        }
    }
}
