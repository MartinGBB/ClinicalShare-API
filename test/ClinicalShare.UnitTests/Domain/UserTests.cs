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
}