using FluentAssertions;
using Microsoft.Extensions.Logging;
using Model.DTOs;
using Model.Entities;
using Moq;
using Services;
using Services.Interfaces.Repository;

namespace Tests.Services;

public class CourseServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ICourseRepository> _courseRepositoryMock;
    private readonly Mock<ILogger<CourseService>> _loggerMock;
    private readonly CourseService _sut;

    public CourseServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger<CourseService>>();
        _courseRepositoryMock = new Mock<ICourseRepository>();

        _unitOfWorkMock.Setup(x => x.Courses).Returns(_courseRepositoryMock.Object);

        _sut = new CourseService(_unitOfWorkMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetAllCoursesAsync_ShoulReturnAllCourses()
    {
        // Arrange
        var expectedCourses = new List<Course>
        {
            new() { CourseId = Guid.NewGuid(), Name = "Math", Description = "Mathematics" },
            new() { CourseId = Guid.NewGuid(), Name = "Physics", Description = "Physics" }
        };

        _courseRepositoryMock
            .Setup(x => x.GetAllCoursesWithGroupsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedCourses);

        // Act
        var result = await _sut.GetAllCoursesAsync();

        // Assert
        result.Should().HaveCount(expectedCourses.Count);
        result.Should().BeEquivalentTo(expectedCourses);
    }

    [Fact]
    public async Task GetCourseByIdAsync_WhenCourseExists_ShouldReturnCourse()
    {
        // Arrange
        var courseId = Guid.NewGuid();
        var expectedCourse = new Course { CourseId = courseId, Name = "Math", Description = "Mathematics" };

        _courseRepositoryMock
            .Setup(x => x.GetByIdAsync(courseId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedCourse);

        // Act
        var result = await _sut.GetCourseByIdAsync(courseId);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedCourse);
    }

    [Fact]
    public async Task GetCourseByIdAsync_WhenCourseDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        var courseId = Guid.NewGuid();
        _courseRepositoryMock
            .Setup(x => x.GetByIdAsync(courseId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Course?)null);

        // Act
        var result = await _sut.GetCourseByIdAsync(courseId);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateCourseAsync_WithValidData_ShouldCreateCourse()
    {
        // Arrange
        var upsertDto = new CourseUpsertDto
        {
            Name = "Math",
            Description = "Math course"
        };

        // Act
        var result = await _sut.CreateCourseAsync(upsertDto);

        // Assert
        result.Should().NotBeNull();
        result.CourseId.Should().NotBeEmpty();
        result.Name.Should().Be(upsertDto.Name);
        result.Description.Should().Be(upsertDto.Description);

        _courseRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Course>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("Math", "")]
    [InlineData("", "Description")]
    [InlineData("Math", null)]
    [InlineData(null, "Description")]
    public async Task CreateCourseAsync_WithInvalidData_ShouldThrowException(string? name, string? description)
    {
        // Arrange
        var upsertDto = new CourseUpsertDto
        {
            Name = name!,
            Description = description!
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _sut.CreateCourseAsync(upsertDto));
    }

    [Fact]
    public async Task UpdateCourseAsync_WhenCourseExistsAndValidData_ShouldUpdateAndReturnTrue()
    {
        // Arrange
        var courseId = Guid.NewGuid();
        var existingCourse = new Course { CourseId = courseId, Name = "Old Name", Description = "Old Description" };
        var upsertDto = new CourseUpsertDto
        {
            Name = "New Name",
            Description = "New Description"
        };

        _courseRepositoryMock
            .Setup(x => x.GetByIdAsync(courseId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingCourse);

        // Act
        var result = await _sut.UpdateCourseAsync(courseId, upsertDto);

        // Assert
        result.Should().BeTrue();
        existingCourse.Name.Should().Be(upsertDto.Name);
        existingCourse.Description.Should().Be(upsertDto.Description);

        _courseRepositoryMock.Verify(x => x.Update(existingCourse), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateCourseAsync_WhenCourseDoesNotExist_ShouldReturnFalse()
    {
        // Arrange
        var courseId = Guid.NewGuid();
        var upsertDto = new CourseUpsertDto
        {
            Name = "New Name",
            Description = "New Description"
        };

        _courseRepositoryMock
            .Setup(x => x.GetByIdAsync(courseId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Course?)null);

        // Act
        var result = await _sut.UpdateCourseAsync(courseId, upsertDto);

        // Assert
        result.Should().BeFalse();
        _courseRepositoryMock.Verify(x => x.Update(It.IsAny<Course>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("", "")]
    [InlineData(null, null)]
    [InlineData(null, "Description")]
    [InlineData("Math", null)]
    public async Task UpdateCourseAsync_WithInvalidData_ShouldReturnFalse(string? newName, string? newDescription)
    {
        // Arrange
        var courseId = Guid.NewGuid();
        var existingCourse = new Course { CourseId = courseId, Name = "Old Name", Description = "Old Description" };
        var upsertDto = new CourseUpsertDto
        {
            Name = newName!,
            Description = newDescription!
        };

        _courseRepositoryMock
            .Setup(x => x.GetByIdAsync(courseId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingCourse);

        // Act
        var result = await _sut.UpdateCourseAsync(courseId, upsertDto);

        // Assert
        result.Should().BeFalse();
        _courseRepositoryMock.Verify(x => x.Update(It.IsAny<Course>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteCourseAsync_WhenCourseHasNoGroups_ShouldDeleteAdnReturnSuccess()
    {
        // Arrange
        var courseId = Guid.NewGuid();
        var existingCourse = new Course
        {
            CourseId = courseId,
            Name = "Math",
            Description = "Math course",
            Groups = []
        };

        _courseRepositoryMock
            .Setup(x => x.GetCourseWithGroupsAsync(courseId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingCourse);

        // Act
        var result = await _sut.DeleteCourseAsync(courseId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();

        _courseRepositoryMock.Verify(x => x.Delete(existingCourse), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteCourseAsync_WhenCourseHasGroups_ShouldReturnFailure()
    {
        // Arrange
        var courseId = Guid.NewGuid();
        var existingCourse = new Course
        {
            CourseId = courseId,
            Name = "Math",
            Description = "Math course",
            Groups = { new() { Name = "Group" } }
        };

        _courseRepositoryMock
            .Setup(x => x.GetCourseWithGroupsAsync(courseId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingCourse);

        // Act
        var result = await _sut.DeleteCourseAsync(courseId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Cannot delete course with groups");

        _courseRepositoryMock.Verify(x => x.Delete(existingCourse), Times.Never);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteCourseAsync_WhenCourseDoesNotExist_ShouldReturnFailure()
    {
        // Arrange
        var courseId = Guid.NewGuid();

        _courseRepositoryMock
            .Setup(x => x.GetCourseWithGroupsAsync(courseId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Course?)null);

        // Act
        var result = await _sut.DeleteCourseAsync(courseId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Course not found");
    }
}
