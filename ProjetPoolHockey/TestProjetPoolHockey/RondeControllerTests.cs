using Microsoft.AspNetCore.Mvc;
using Moq;
using ProjetPoolHockey.Controllers;
using ProjetPoolHockey.Data;
using ProjetPoolHockey.Models;
using ProjetPoolHockey.Services.IServices;
using Microsoft.EntityFrameworkCore;
using Xunit;
using System.Linq;
using System.Threading.Tasks;
using ProjetPoolHockey.Utility;

namespace ProjetPoolHockey.Tests
{
    public class RondeControllerTests
    {
        private readonly Mock<IRondeService> _mockRondeService;
        private readonly ProjetPoolHockeyContext _context;
        private readonly RondeController _controller;

        public RondeControllerTests()
        {
            // Utilisation de InMemoryDatabase pour simuler la base de données
            var options = new DbContextOptionsBuilder<ProjetPoolHockeyContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;
            _context = new ProjetPoolHockeyContext(options);

            _mockRondeService = new Mock<IRondeService>();
            _controller = new RondeController(_context, _mockRondeService.Object);
        }

        [Fact]
        public async Task Edit_WithValidId_ReturnsViewWithRonde()
        {
            // Arrange
            var rondeId = 1;
            var ronde = new Ronde { Id = rondeId, Numero = 2, Statut = Statut.EnCours, SaisonId = 1 };
            _mockRondeService.Setup(service => service.GetByIdAsync(rondeId))
                             .ReturnsAsync(ronde);

            // Act
            var result = await _controller.Edit(rondeId);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<Ronde>(viewResult.Model);
            Assert.Equal(rondeId, model.Id);
        }

        [Fact]
        public async Task Edit_WithNullId_ReturnsNotFound()
        {
            // Arrange
            int? rondeId = null;

            // Act
            var result = await _controller.Edit(rondeId);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Edit_WithInvalidRonde_ReturnsNotFound()
        {
            // Arrange
            var rondeId = 1;
            _mockRondeService.Setup(service => service.GetByIdAsync(rondeId))
                             .ReturnsAsync((Ronde)null);

            // Act
            var result = await _controller.Edit(rondeId);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Edit_WithModelStateInvalid_ReturnsViewWithErrors()
        {
            // Arrange
            var rondeId = 1;
            var ronde = new Ronde { Id = rondeId, Numero = 2, Statut = Statut.EnCours, SaisonId = 1 };
            _mockRondeService.Setup(service => service.GetByIdAsync(rondeId))
                             .ReturnsAsync(ronde);
            _controller.ModelState.AddModelError("Numero", "Le numéro est invalide");

            // Act
            var result = await _controller.Edit(rondeId);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal(ronde, viewResult.Model);
            Assert.True(viewResult.ViewData.ModelState.ContainsKey("Numero"));
        }

        [Fact]
        public async Task Edit_WithValidData_CallsUpdateServiceAndRedirects()
        {
            // Arrange
            var rondeId = 1;
            var ronde = new Ronde { Id = rondeId, Numero = 2, Statut = Statut.EnCours, SaisonId = 1 };
            _mockRondeService.Setup(service => service.GetByIdAsync(rondeId))
                             .ReturnsAsync(ronde);
            _mockRondeService.Setup(service => service.UpdateRondeAsync(It.IsAny<Ronde>()))
                             .ReturnsAsync(true);

            // Act
            var result = await _controller.Edit(rondeId, ronde);

            // Assert
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
            _mockRondeService.Verify(service => service.UpdateRondeAsync(It.IsAny<Ronde>()), Times.Once);
        }

        [Fact]
        public async Task Edit_WithFailedUpdate_ReturnsViewWithErrorMessage()
        {
            // Arrange
            var rondeId = 1;
            var ronde = new Ronde { Id = rondeId, Numero = 2, Statut = Statut.EnCours, SaisonId = 1 };
            _mockRondeService.Setup(service => service.GetByIdAsync(rondeId))
                             .ReturnsAsync(ronde);
            _mockRondeService.Setup(service => service.UpdateRondeAsync(It.IsAny<Ronde>()))
                             .ReturnsAsync(false);

            // Act
            var result = await _controller.Edit(rondeId, ronde);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal(ronde, viewResult.Model);
            Assert.Contains("Une erreur s'est produite lors de la mise à jour de la ronde.", viewResult.ViewData.ModelState[""].Errors[0].ErrorMessage);
        }
    }
}
