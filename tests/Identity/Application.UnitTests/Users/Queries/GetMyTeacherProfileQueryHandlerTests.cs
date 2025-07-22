using System.Security.Claims;
using Identity.Application.Common.Interfaces;
using Identity.Application.Users.Queries.GetTeacherProfile;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Moq;
using NUnit.Framework;

namespace Identity.Application.UnitTests.Users.Queries;

[TestFixture]
public class GetMyTeacherProfileQueryHandlerTests
{
    private Mock<IMediator> _mediatorMock;
    private Mock<IHttpContextAccessor> _httpContextAccessorMock;
    private Mock<HttpContext> _httpContextMock;
    private Mock<ClaimsPrincipal> _userMock;
    private GetMyTeacherProfileQueryHandler _handler;

    [SetUp]
    public void SetUp()
    {
        _mediatorMock = new Mock<IMediator>();
        _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        _httpContextMock = new Mock<HttpContext>();
        _userMock = new Mock<ClaimsPrincipal>();

        _handler = new GetMyTeacherProfileQueryHandler(_mediatorMock.Object, _httpContextAccessorMock.Object);
    }

    [Test]
    public async Task Handle_ShouldReturnTeacherProfile_WhenUserIsAuthenticated()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var expectedResponse = new GetTeacherProfileResponse
        {
            UserId = userId,
            Email = "teacher@test.com",
            UserName = "teacher1",
            FirstName = "John",
            LastName = "Doe",
            FullName = "John Doe",
            Specialization = "Mathematics",
            IsProfileComplete = true,
            HasSpecialization = true
        };

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString())
        };

        _userMock.Setup(x => x.FindFirst(ClaimTypes.NameIdentifier))
            .Returns(claims.First());

        _httpContextMock.Setup(x => x.User).Returns(_userMock.Object);
        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(_httpContextMock.Object);

        _mediatorMock.Setup(x => x.Send(It.IsAny<GetTeacherProfileQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        var query = new GetMyTeacherProfileQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.UserId, Is.EqualTo(userId));
        Assert.That(result.Email, Is.EqualTo("teacher@test.com"));
        Assert.That(result.Specialization, Is.EqualTo("Mathematics"));

        _mediatorMock.Verify(x => x.Send(
            It.Is<GetTeacherProfileQuery>(q => q.UserId == userId),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public void Handle_ShouldThrowUnauthorizedAccessException_WhenUserNotAuthenticated()
    {
        // Arrange
        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns((HttpContext?)null);
        var query = new GetMyTeacherProfileQuery();

        // Act & Assert
        Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await _handler.Handle(query, CancellationToken.None));
    }

    [Test]
    public void Handle_ShouldThrowUnauthorizedAccessException_WhenUserIdClaimMissing()
    {
        // Arrange
        _userMock.Setup(x => x.FindFirst(ClaimTypes.NameIdentifier))
            .Returns((Claim?)null);

        _httpContextMock.Setup(x => x.User).Returns(_userMock.Object);
        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(_httpContextMock.Object);

        var query = new GetMyTeacherProfileQuery();

        // Act & Assert
        Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await _handler.Handle(query, CancellationToken.None));
    }
}