using ClinicalShare.Domain.Entities;
using ClinicalShare.Domain.Enums;

namespace ClinicalShare.UnitTests.Domain;

public class UserTests
{
  private static User GetUser()
  {
    return new User("email@email.com", "123", Gender.F, "Mary", "Doe");
  }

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
    var email = "emaiL@emaiL.com";

    // Act
    var user = new User(email, "123", Gender.M, "John", "Doe");
    // Assert
    Assert.Equal(email.ToLowerInvariant(), user.Email);
    Assert.NotEqual(Guid.Empty, user.Id);
  }

  [Fact]
  public void UpdatePersonalData_ShouldUpdateProperties_WhenDataIsValid()
  {
    var newLastName = "Sena";
    var newGender = Gender.O;

    var user = GetUser();

    Thread.Sleep(1);
    user.UpdatePersonalData(user.Name, newLastName, newGender);

    Assert.Equal(newLastName, user.LastName);
    Assert.Equal(newGender, user.Gender);
    Assert.True(user.CreatedAt < user.UpdatedAt);
  }

  [Fact]
  public void UpdatePassword_ShouldUpdatePassword_WhenNewPasswordIsNotEmpty()
  {
    var user = GetUser();
    var newPassword = "newPassword";
    var oldPassword = user.Password;

    user.UpdatePassword(newPassword);
    Thread.Sleep(1);

    Assert.NotEqual(oldPassword, newPassword);
    Assert.NotEqual(oldPassword, user.Password);
    Assert.Equal(newPassword, user.Password);
    Assert.True(user.UpdatedAt > user.CreatedAt);
  }

  [Fact]
  public void UpdatePassword_ShouldThrowException_WhenPasswordIsEmpty()
  {
    var user = GetUser();

    var error = Assert.Throws<ArgumentException>(() =>
      user.UpdatePassword("")
    );

    Assert.Equal("Precisa preencher a nova Senha", error.Message);
  }
}