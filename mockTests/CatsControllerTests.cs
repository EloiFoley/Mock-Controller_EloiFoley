using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using mock.depart.Controllers;
using mock.depart.Models;
using mock.depart.Services;
using mock.Exceptions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mockTests
{
    [TestClass()]
    public class CatsControllerTests
    {
        [TestMethod]
        public void Delete_CatNotFound()
        {
            //Arrange
            Mock<CatsService> catsServiceMock = new Mock<CatsService>();
            Mock<CatsController> catsControllerMock = new Mock<CatsController>(catsServiceMock.Object) { CallBase = true };

            catsServiceMock.Setup(c => c.Get(It.IsAny<int>())).Returns(value: null);
            catsControllerMock.Setup(c => c.UserId).Returns("1");
            //Act
            var actionResult = catsControllerMock.Object.DeleteCat(0);
            var result = actionResult.Result as NotFoundResult;

            //Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void Delete_WrongOwner()
        {
            //Arrange
            Mock<CatsService> catsServiceMock = new Mock<CatsService>();
            Mock<CatsController> catsControllerMock = new Mock<CatsController>(catsServiceMock.Object) { CallBase = true };

            CatOwner co = new CatOwner()
            {
                Id = "11111"
            };
            Cat c = new Cat()
            {
                Id = 1,
                Name = "Momo",
                CatOwner = co,
                CuteLevel = Cuteness.Amazing
            };

            catsServiceMock.Setup(c => c.Get(It.IsAny<int>())).Returns(c);
            catsControllerMock.Setup(c => c.UserId).Returns("1");

            //Act
            var actionResult = catsControllerMock.Object.DeleteCat(0);
            var result = actionResult.Result as BadRequestObjectResult;

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Cat is not yours", result.Value);
        }

        [TestMethod]
        public void Delete_CatTooCute()
        {
            //Arrange
            Mock<CatsService> catsServiceMock = new Mock<CatsService>();
            Mock<CatsController> catsControllerMock = new Mock<CatsController>(catsServiceMock.Object) { CallBase = true };

            CatOwner co = new CatOwner()
            {
                Id = "1"
            };
            Cat c = new Cat()
            {
                Id = 1,
                Name = "Momo",
                CatOwner = co,
                CuteLevel = Cuteness.Amazing
            };

            catsServiceMock.Setup(c => c.Get(It.IsAny<int>())).Returns(c);
            catsControllerMock.Setup(c => c.UserId).Returns("1");

            //Act
            var actionResult = catsControllerMock.Object.DeleteCat(0);
            var result = actionResult.Result as BadRequestObjectResult;

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Cat is too cute", result.Value);
        }

        [TestMethod]
        public void Delete_CatOk()
        {
            //Arrange
            Mock<CatsService> catsServiceMock = new Mock<CatsService>();
            Mock<CatsController> catsControllerMock = new Mock<CatsController>(catsServiceMock.Object) { CallBase = true };

            CatOwner co = new CatOwner()
            {
                Id = "1"
            };
            Cat c = new Cat()
            {
                Id = 1,
                Name = "Momo",
                CatOwner = co,
                CuteLevel = Cuteness.BarelyOk
            };

            catsServiceMock.Setup(c => c.Get(It.IsAny<int>())).Returns(c);
            catsServiceMock.Setup(c => c.Delete(It.IsAny<int>())).Returns(c);
            catsControllerMock.Setup(c => c.UserId).Returns("1");

            //Act
            var actionResult = catsControllerMock.Object.DeleteCat(0);
            var result = actionResult.Result as OkObjectResult;

            //Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(c, result.Value);
        }

        [TestMethod]
        public void Delete_Code18()
        {
            //Arrange
            Mock<CatsService> catsServiceMock = new Mock<CatsService>();
            Mock<CatsController> catsControllerMock = new Mock<CatsController>(catsServiceMock.Object) { CallBase = true };

            CatOwner co = new CatOwner()
            {
                Id = "1"
            };
            Cat c = new Cat()
            {
                Id = 1,
                Name = "Momo",
                CatOwner = co,
                CuteLevel = Cuteness.BarelyOk
            };

            catsServiceMock.Setup(c => c.Get(It.IsAny<int>())).Throws(new Code18Exception());
            catsControllerMock.Setup(c => c.UserId).Returns("1");

            //Act
            var actionResult = catsControllerMock.Object.DeleteCat(0);
            var result = actionResult.Result as UnauthorizedResult;

            //Assert
            Assert.IsNotNull(result);
        }
    }
}
