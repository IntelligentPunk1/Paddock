using Paddock.Core.Models;
using Paddock.Core.Services;

namespace Paddock.Core.Tests;

public sealed class GroupProtectionTests
{
    [Theory]
    [InlineData("0123", true)]
    [InlineData("С пробелом 🔑", false)]
    public void CredentialsAreSaltedAndSurviveJson(string secret, bool pin)
    {
        var first = GroupCredential.Create(secret, pin);
        var next = GroupCredential.Create(secret, pin);
        Assert.NotEqual(first.Salt, next.Salt);
        Assert.NotEqual(first.Hash, next.Hash);
        var json = SettingsService.ToJson(first);
        Assert.DoesNotContain("secret", json);
        var loaded = SettingsService.FromJson<GroupCredential>(json)!;
        Assert.True(loaded.Matches(secret));
        Assert.False(loaded.Matches(secret + "1"));
        Assert.Equal(pin, loaded.IsPin);
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("    ", false)]
    [InlineData("123", true)]
    [InlineData("1a23", true)]
    [InlineData("１２３４", true)]
    public void InvalidInputIsRejected(string value, bool pin)
        => Assert.False(GroupCredential.Valid(value, pin));

    [Fact]
    public void MissingOrDamagedHashDoesNotUnlock()
    {
        Assert.False(new GroupCredential().Matches("1234"));
        Assert.False(new GroupCredential { Salt = new string('!', 24), Hash = new string('!', 44) }.Matches("1234"));
        Assert.Null(SettingsService.FromJson<PaddockModel>("{}")!.Protection);
    }

    [Fact]
    public void ProtectionSurvivesRestartAndMetadataRecoveryWithoutChangingPositionLock()
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var file = Path.Combine(root.FullName, "settings.json");
            var store = new IconStore(root.FullName, Path.Combine(root.FullName, "store"));
            var manager = new PaddockManager(new SettingsService(file), store);
            var group = manager.CreatePaddock("Games", 1, 2, 300, 400);
            group.Locked = true;
            var credential = GroupCredential.Create("sample secret", false);
            Assert.True(manager.SetProtection(group, credential));
            Assert.DoesNotContain("sample secret", File.ReadAllText(file));
            var saved = new SettingsService(file).GetActiveCorral().Paddocks.Single();
            Assert.True(saved.IsRolledUp && saved.Locked);
            Assert.True(saved.Protection!.Matches("sample secret"));
            var recovery = new PaddockManager(new SettingsService(Path.Combine(root.FullName, "recovered.json")), store);
            Assert.True(recovery.RestoreFromFolder(group.Id)!.Protection!.Matches("sample secret"));
            Assert.True(manager.SetProtection(group, GroupCredential.Create("0034", true)));
            Assert.True(group.Protection!.Matches("0034"));
            Assert.False(group.Protection.Matches("sample secret"));
            Assert.True(manager.SetProtection(group, null));
            Assert.Null(new SettingsService(file).GetActiveCorral().Paddocks.Single().Protection);
            Assert.True(group.Locked);
        }
        finally { root.Delete(true); }
    }
}
