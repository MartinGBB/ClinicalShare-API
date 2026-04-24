using ClinicalShare.Domain.Entities;

namespace ClinicalShare.UnitTests.Domain;

public class ClinicalProfileTest
{
  [Fact]
  public void Constructor_ShouldThrowException_WhenHaveNullInMandatoryProperties()
  {
    var fullName = "";
    var bloodType = "";
    var emergencyContactName = "";
    var emergencyContactPhone = "";

    Assert.Throws<ArgumentException>(() =>
      new ClinicalProfile(
        Guid.NewGuid(),
        fullName,
        bloodType,
        emergencyContactName,
        emergencyContactPhone
      )
    );
  }
};
