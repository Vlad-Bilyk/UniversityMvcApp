using FluentAssertions;
using Microsoft.Extensions.Logging;
using Model.Entities;
using Moq;
using Services;
using Services.Interfaces.Repository;

namespace Tests.Services;

public class StudentServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IStudentRepository> _studentRepositoryMock;
    private readonly Mock<IGroupRepository> _groupRepositoryMock;
    private readonly Mock<ILogger<StudentService>> _loggerMock;
    private readonly StudentService _sut;

    public StudentServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _studentRepositoryMock = new Mock<IStudentRepository>();
        _groupRepositoryMock = new Mock<IGroupRepository>();
        _loggerMock = new Mock<ILogger<StudentService>>();

        _unitOfWorkMock.Setup(x => x.Students).Returns(_studentRepositoryMock.Object);
        _unitOfWorkMock.Setup(x => x.Groups).Returns(_groupRepositoryMock.Object);

        _sut = new StudentService(_unitOfWorkMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetAllStudentsAsync_ShoulReturnAllStudents()
    {
        // Arrange
        var expectedStudents = new List<Student>
        {
            new() { StudentId = Guid.NewGuid(), FirstName = "John", LastName = "Doe", GroupId = Guid.NewGuid() },
            new() { StudentId = Guid.NewGuid(), FirstName = "Jane", LastName = "Smith", GroupId = Guid.NewGuid() }
        };

        _studentRepositoryMock
            .Setup(x => x.GetAllStudentsWithDetailsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedStudents);

        // Act
        var result = await _sut.GetAllStudentsAsync();

        // Assert
        result.Should().HaveCount(expectedStudents.Count);
        result.Should().BeEquivalentTo(expectedStudents);
    }

    [Fact]
    public async Task GetStudentByIdAsync_WhenStudentExists_ShouldReturnStudent()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var expectedStudent = new Student { StudentId = studentId, FirstName = "John", LastName = "Doe", GroupId = Guid.NewGuid() };

        _studentRepositoryMock
            .Setup(x => x.GetByIdAsync(studentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedStudent);

        // Act
        var result = await _sut.GetStudentByIdAsync(studentId);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedStudent);
    }

    [Fact]
    public async Task GetStudentByIdAsync_WhenStudentDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        _studentRepositoryMock
            .Setup(x => x.GetByIdAsync(studentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Student?)null);

        // Act
        var result = await _sut.GetStudentByIdAsync(studentId);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetStudentsByGroupAsync_WhenGroupExist_ShouldReturnStudentsForGroup()
    {
        // Arrange
        var groupId = Guid.NewGuid();
        var group = new Group { GroupId = groupId, Name = "GR-01", CourseId = Guid.NewGuid() };

        var expectedStudents = new List<Student>
        {
            new() { StudentId = Guid.NewGuid(), FirstName = "John", LastName = "Doe", GroupId = groupId },
            new() { StudentId = Guid.NewGuid(), FirstName = "Jane", LastName = "Smith", GroupId = groupId }
        };

        _groupRepositoryMock
            .Setup(x => x.GetByIdAsync(groupId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(group);

        _studentRepositoryMock
            .Setup(x => x.GetStudentsByGroupAsync(groupId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedStudents);

        // Act
        var result = await _sut.GetStudentsByGroupAsync(groupId);

        // Assert
        result.Should().HaveCount(expectedStudents.Count);
        result.Should().OnlyContain(g => g.GroupId == groupId);
    }

    [Fact]
    public async Task GetStudentsByGroupAsync_WhenGroupDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var groupId = Guid.NewGuid();
        var expectedStudents = new List<Student>
        {
            new() { StudentId = Guid.NewGuid(), FirstName = "John", LastName = "Doe", GroupId = groupId },
            new() { StudentId = Guid.NewGuid(), FirstName = "Jane", LastName = "Smith", GroupId = groupId }
        };

        _studentRepositoryMock
            .Setup(x => x.GetStudentsByGroupAsync(groupId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedStudents);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _sut.GetStudentsByGroupAsync(groupId));
    }

    [Fact]
    public async Task CreateStudentAsync_WithValidData_ShouldCreateStudent()
    {
        // Arrange
        var firstName = "John";
        var lastName = "Doe";
        var groupId = Guid.NewGuid();
        var group = new Group { GroupId = groupId, Name = "GR-01", CourseId = Guid.NewGuid() };

        _groupRepositoryMock
            .Setup(x => x.GetByIdAsync(groupId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(group);

        // Act
        var result = await _sut.CreateStudentAsync(firstName, lastName, groupId);

        // Assert
        result.Should().NotBeNull();
        result.FirstName.Should().Be(firstName);
        result.LastName.Should().Be(lastName);
        result.GroupId.Should().Be(groupId);

        _studentRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("", "Doe")]
    [InlineData("John", "")]
    [InlineData(null, "Doe")]
    [InlineData("John", null)]
    public async Task CreateStudentAsync_WithInvalidData_ShouldThrowException(string? firstName, string? lastName)
    {
        // Arrange
        var groupId = Guid.NewGuid();

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _sut.CreateStudentAsync(firstName!, lastName!, groupId));
    }

    [Fact]
    public async Task UpdateStudentAsync_WhenStudentExistsAndValidData_ShouldUpdateAndReturnTrue()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var groupId = Guid.NewGuid();
        var existingStudent = new Student { StudentId = Guid.NewGuid(), FirstName = "John", LastName = "Doe", GroupId = groupId };

        var newFirstName = "Jane";
        var newLastName = "Smith";

        _studentRepositoryMock
            .Setup(x => x.GetByIdAsync(studentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingStudent);

        // Act
        var result = await _sut.UpdateStudentAsync(studentId, newFirstName, newLastName);

        // Assert
        result.Should().BeTrue();
        existingStudent.FirstName.Should().Be(newFirstName);
        existingStudent.LastName.Should().Be(newLastName);
        existingStudent.GroupId.Should().Be(groupId);

        _studentRepositoryMock.Verify(x => x.Update(existingStudent), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateStudentAsync_WhenStudentDoesNotExist_ShouldReturnFalse()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var newFirstName = "Jane";
        var newLastName = "Smith";

        _studentRepositoryMock
            .Setup(x => x.GetByIdAsync(studentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Student?)null);

        // Act
        var result = await _sut.UpdateStudentAsync(studentId, newFirstName, newLastName);

        // Assert
        result.Should().BeFalse();
        _studentRepositoryMock.Verify(x => x.Update(It.IsAny<Student>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("", "Doe")]
    [InlineData("John", "")]
    [InlineData(null, "Doe")]
    [InlineData("John", null)]
    public async Task UpdateStudentAsync_WithInvalidData_ShouldReturnFalse(string? newFirstName, string? newLastName)
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var existingStudent = new Student { StudentId = Guid.NewGuid(), FirstName = "John", LastName = "Doe", GroupId = Guid.NewGuid() };

        _studentRepositoryMock
            .Setup(x => x.GetByIdAsync(studentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingStudent);

        // Act
        var result = await _sut.UpdateStudentAsync(studentId, newFirstName!, newLastName!);

        // Assert
        result.Should().BeFalse();
        _studentRepositoryMock.Verify(x => x.Update(It.IsAny<Student>()), Times.Never);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteStudentAsync_WhenStudentExist_ShouldDeleteAdnReturnSuccess()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var existingStudent = new Student { StudentId = Guid.NewGuid(), FirstName = "John", LastName = "Doe", GroupId = Guid.NewGuid() };

        _studentRepositoryMock
            .Setup(x => x.GetByIdAsync(studentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingStudent);

        // Act
        var result = await _sut.DeleteStudentAsync(studentId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();

        _studentRepositoryMock.Verify(x => x.Delete(existingStudent), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteStudentAsync_WhenStudentDoesNotExist_ShouldReturnFailure()
    {
        // Arrange
        var studentId = Guid.NewGuid();

        _studentRepositoryMock
            .Setup(x => x.GetByIdAsync(studentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Student?)null);

        // Act
        var result = await _sut.DeleteStudentAsync(studentId);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Student not found");
    }
}
