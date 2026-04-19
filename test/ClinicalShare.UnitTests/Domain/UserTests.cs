using ClinicalShare.Domain.Entities;
using ClinicalShare.Domain.Enums;

namespace ClinicalShare.UnitTests.Domain;

public class UserTests
{
  [Fact]
  public void Constructor_ShouldThrowException_WhenNameIsEmpty()
  {
    // Arange
    var name = "";

    // Act
    var error = Assert.Throws<ArgumentException>(() =>
      new User("email@email.com", "123", Gender.M, name, "Doe")
    );

    // Assert
    Assert.Equal("Precisa preencher o Nome", error.Message);
  }

  [Fact]
  public void Constructor_ShouldThrowException_WhenEmailIsEmpty()
  {
    // Arange
    var email = "";
    // Act
    var error = Assert.Throws<ArgumentException>(() =>
      new User(email, "123", Gender.M, "John", "Doe")
    );
    // Assert
    Assert.Equal("Precisa preencher o Email", error.Message);
  }

  [Fact]
  public void Constructor_ShouldCreateUser_WhenDataIsValid()
  {
    // Arrange
    var email = "email@emaiL.com";

    // Act
    var user = new User(email, "1234", Gender.F, "John", "Doe");
    // Assert
    Assert.Equal(email.ToLowerInvariant(), user.Email);
    Assert.NotEqual(Guid.Empty, user.Id);
  }

  [Fact]
  public void UpdatePersonalData_ShouldUpdateProperties_WhenDataIsValid()
  {
    var newLastName = "Sena";
    var newGender = Gender.O;

    var user = new User("email@emaiL.com", "123", Gender.F, "Mary", "Doe");

    Thread.Sleep(1);
    user.UpdatePersonalData(user.Name, newLastName, newGender);

    Assert.Equal(newLastName, user.LastName);
    Assert.Equal(newGender, user.Gender);
    Assert.True(user.CreatedAt < user.UpdatedAt);
  }
}