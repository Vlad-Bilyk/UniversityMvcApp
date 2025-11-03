using FluentAssertions;
using Microsoft.Extensions.Logging;
using Model.Entities;
using Moq;
using Services;
using Services.Interfaces.Repository;

namespace Tests.Services;

public class GroupServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IGroupRepository> _groupRepositoryMock;
    private readonly Mock<ICourseRepository> _courseRepositoryMock;
    private readonly Mock<ILogger<GroupService>> _loggerMock;
    private readonly GroupService _sut;

    public GroupServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _groupRepositoryMock = new Mock<IGroupRepository>();
        _courseRepositoryMock = new Mock<ICourseRepository>();
        _loggerMock = new Mock<ILogger<GroupService>>();

        _unitOfWorkMock.Setup(x => x.Groups).Returns(_groupRepositoryMock.Object);
        _unitOfWorkMock.Setup(x => x.Courses).Returns(_courseRepositoryMock.Object);

        _sut = new GroupService(_unitOfWorkMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetAllGroupsAsync_ShoulReturnAllGroups()
    {
        // Arrange
        var expectedGroups = new List<Group>
        {
            new() { GroupId = Guid.NewGuid(), Name = "GR-01", CourseId = Guid.NewGuid() },
            new() { GroupId = Guid.NewGuid(), Name = "GR-02", CourseId = Guid.NewGuid() }
        };

        _groupRepositoryMock
            .Setup(x => x.GetAllGroupsWithDetailsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedGroups);

        // Act
        var result = await _sut.GetAllGroupsAsync();

        // Assert
        result.Should().HaveCount(expectedGroups.Count);
        result.Should().BeEquivalentTo(expectedGroups);
    }

    [Fact]
    public async Task GetGroupByIdAsync_WhenGroupExists_ShouldReturnGroup()
    {
        // Arrange
        var groupId = Guid.NewGuid();
        var expectedGroup = new Group { GroupId = groupId, Name = "GR-01", CourseId = Guid.NewGuid() };

        _groupRepositoryMock
            .Setup(x => x.GetByIdAsync(groupId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedGroup);

        // Act
        var result = await _sut.GetGroupByIdAsync(groupId);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedGroup);
    }

    [Fact]
    public async Task GetGroupByIdAsync_WhenGroupDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        var groupId = Guid.NewGuid();
        _groupRepositoryMock
            .Setup(x => x.GetByIdAsync(groupId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Group?)null);

        // Act
        var result = await _sut.GetGroupByIdAsync(groupId);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetGroupsByCourseAsync_WhenCourseExist_ShouldReturnGroupsForCourse()
    {
        // Arrange
        var courseId = Guid.NewGuid();
        var course = new Course { CourseId = courseId, Name = "Math", Description = "Math course" };

        var expectedGroups = new List<Group>
        {
            new() { GroupId = Guid.NewGuid(), Name = "Group 1", CourseId = courseId },
            new() { GroupId = Guid.NewGuid(), Name = "Group 2", CourseId = courseId }
        };

        _courseRepositoryMock
            .Setup(x => x.GetByIdAsync(courseId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(course);

        _groupRepositoryMock
            .Setup(x => x.GetGroupsByCourseAsync(courseId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedGroups);

        // Act
        var result = await _sut.GetGroupsByCourseAsync(courseId);

        // Assert
        result.Should().HaveCount(expectedGroups.Count);
        result.Should().OnlyContain(g => g.CourseId == courseId);
    }

    [Fact]
    public async Task GetGroupsByCourseAsync_WhenCourseDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var courseId = Guid.NewGuid();
        var expectedGroups = new List<Group>
        {
            new() { GroupId = Guid.NewGuid(), Name = "Group 1", CourseId = courseId },
            new() { GroupId = Guid.NewGuid(), Name = "Group 2", CourseId = courseId }
        };

        _groupRepositoryMock
            .Setup(x => x.GetGroupsByCourseAsync(courseId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedGroups);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _sut.GetGroupsByCourseAsync(courseId));
    }

    [Fact]
    public async Task CreateGroupAsync_WithValidData_ShouldCreateGroup()
    {
        // Arrange
        var groupName = "GR-01";
        var courseId = Guid.NewGuid();
        var course = new Course { CourseId = courseId, Name = "Math", Description = "Math course" };

        _courseRepositoryMock
            .Setup(x => x.GetByIdAsync(courseId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(course);

        // Act
        var result = await _sut.CreateGroupAsync(groupName, courseId);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(groupName);
        result.CourseId.Should().Be(courseId);

        _groupRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Group>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task CreateGroupAsync_WithInvalidData_ShouldThrowException(string? groupName)
    {
        // Arrange
        var courseId = Guid.NewGuid();

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _sut.CreateGroupAsync(groupName!, courseId));
    }

    [Fact]
    public async Task UpdateGroupAsync_WhenGroupExistsAndValidData_ShouldUpdateAndReturnTrue()
    {
        // Arrange
        var groupId = Guid.NewGuid();
        var courseId = Guid.NewGuid();
        var existingGroup = new Group { GroupId = groupId, Name = "Old Name", CourseId = courseId };
        var newName = "New Name";

        _groupRepositoryMock
            .Setup(x => x.GetByIdAsync(groupId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingGroup);

        // Act
        var result = await _sut.UpdateGroupAsync(groupId, newName);

        // Assert
        result.Should().BeTrue();
        existingGroup.Name.Should().Be(newName);
        existingGroup.CourseId.Should().Be(courseId);

        _groupRepositoryMock.Verify(x => x.Update(existingGroup), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateGroupAsync_WhenGroupDoesNotExist_ShouldReturnFalse()
    {
        // Arrange
        var groupId = Guid.NewGuid();
        var newName = "New Name";

        _groupRepositoryMock
            .Setup(x => x.GetByIdAsync(groupId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Group?)null);

        // Act
        var result = await _sut.UpdateGroupAsync(groupId, newName);

        // Assert
        result.Should().BeFalse();
        _groupRepositoryMock.Verify(x => x.Update(It.IsAny<Group>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task UpdateGroupAsync_WithInvalidData_ShouldReturnFalse(string? newName)
    {
        // Arrange
        var groupId = Guid.NewGuid();
        var existingGroup = new Group { GroupId = groupId, Name = "Old Name", CourseId = Guid.NewGuid() };

        _groupRepositoryMock
            .Setup(x => x.GetByIdAsync(groupId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingGroup);

        // Act
        var result = await _sut.UpdateGroupAsync(groupId, newName!);

        // Assert
        result.Should().BeFalse();
        _groupRepositoryMock.Verify(x => x.Update(It.IsAny<Group>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteGroupAsync_WhenGroupHasNoStudents_ShouldDeleteAdnReturnSuccess()
    {
        // Arrange
        var groupId = Guid.NewGuid();
        var existingGroup = new Group
        {
            GroupId = groupId,
            Name = "GR-01",
            CourseId = Guid.NewGuid(),
            Students = []
        };

        _groupRepositoryMock
            .Setup(x => x.GetGroupWithStudentsAsync(groupId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingGroup);

        // Act
        var result = await _sut.DeleteGroupAsync(groupId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();

        _groupRepositoryMock.Verify(x => x.Delete(existingGroup), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteGroupAsync_WhenGroupHasStudents_ShouldReturnFailure()
    {
        // Arrange
        var groupId = Guid.NewGuid();
        var existingGroup = new Group
        {
            GroupId = groupId,
            Name = "GR-01",
            CourseId = Guid.NewGuid(),
            Students = { new Student { FirstName = "Mark", LastName = "Test" } }
        };

        _groupRepositoryMock
            .Setup(x => x.GetGroupWithStudentsAsync(groupId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingGroup);

        // Act
        var result = await _sut.DeleteGroupAsync(groupId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Cannot delete group with students");

        _groupRepositoryMock.Verify(x => x.Delete(existingGroup), Times.Never);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteGroupAsync_WhenGroupDoesNotExist_ShouldReturnFailure()
    {
        // Arrange
        var groupId = Guid.NewGuid();

        _groupRepositoryMock
            .Setup(x => x.GetGroupWithStudentsAsync(groupId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Group?)null);

        // Act
        var result = await _sut.DeleteGroupAsync(groupId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Group not found");
    }
}
