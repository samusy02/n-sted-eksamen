using Nsted.Services;

namespace Nsted.Tests;

/// <summary>
/// Tester at passord hashes med BCrypt og kan verifiseres – passord lagres aldri i klartekst.
/// </summary>
public class UserServiceTester
{
    private readonly UserService _userService = new();

    [Fact]
    public void HashPassword_ReturnererIkkeKlartekst()
    {
        var hash = _userService.HashPassword("Passord123");
        Assert.NotEqual("Passord123", hash);
    }

    [Fact]
    public void VerifyPassword_MedRiktigPassord_ErSant()
    {
        var hash = _userService.HashPassword("Passord123");
        Assert.True(_userService.VerifyPassword("Passord123", hash));
    }

    [Fact]
    public void VerifyPassword_MedFeilPassord_ErUsant()
    {
        var hash = _userService.HashPassword("Passord123");
        Assert.False(_userService.VerifyPassword("FeilPassord", hash));
    }

    [Fact]
    public void HashPassword_GirUlikHashForSammePassord()
    {
        // BCrypt bruker et tilfeldig salt, så to hasher av samme passord blir forskjellige.
        Assert.NotEqual(_userService.HashPassword("Passord123"), _userService.HashPassword("Passord123"));
    }
}
