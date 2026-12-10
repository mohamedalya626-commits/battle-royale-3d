using System;
using System.Reflection;
using NUnit.Framework;

public class ProjectSmokeTests
{
    private static Type FindProjectType(string typeName)
    {
        Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
        foreach (Assembly assembly in assemblies)
        {
            Type type = assembly.GetType(typeName, false);
            if (type != null) return type;
        }
        return null;
    }

    [TestCase("ThirdPersonMotor")]
    [TestCase("OrbitCamera")]
    [TestCase("PlayerAnimatorDriver")]
    [TestCase("Health")]
    [TestCase("BasicRifle")]
    [TestCase("PracticeDummy")]
    [TestCase("MatchFlow")]
    [TestCase("SimpleCombatHUD")]
    public void CoreGameplayScriptCompilesAndLoads(string typeName)
    {
        Assert.That(FindProjectType(typeName), Is.Not.Null,
            typeName + " was not found. Check Unity compilation errors and script filenames.");
    }

    [Test]
    public void PlayerMotorExposesExpectedMovementSettings()
    {
        Type type = FindProjectType("ThirdPersonMotor");
        Assert.That(type, Is.Not.Null);
        Assert.That(type.GetField("walkSpeed"), Is.Not.Null);
        Assert.That(type.GetField("sprintSpeed"), Is.Not.Null);
        Assert.That(type.GetField("jumpHeight"), Is.Not.Null);
    }

    [Test]
    public void RifleExposesFireAndReloadControls()
    {
        Type type = FindProjectType("BasicRifle");
        Assert.That(type, Is.Not.Null);
        Assert.That(type.GetMethod("Fire"), Is.Not.Null);
        Assert.That(type.GetProperty("AmmoInMagazine"), Is.Not.Null);
    }
}
