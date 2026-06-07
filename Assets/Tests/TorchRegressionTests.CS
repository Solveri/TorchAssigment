// ============================================================
//  REGRESSION TESTS
//  Guard against previously fixed bugs being reintroduced.
// ============================================================
using NUnit.Framework;
using UnityEngine;

[TestFixture]
public class TorchRegressionTests
{
    private GameObject _torchGO;
    private Torch _torch;

    [SetUp]
    public void SetUp()
    {
        _torchGO = new GameObject("Torch");
        _torchGO.AddComponent<Light>();
        _torch = _torchGO.AddComponent<Torch>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_torchGO);
    }

    /// <summary>
    /// Regression: Bug #001 — Torch.Light() previously toggled IsLit off
    /// when called on an already-lit torch.
    /// </summary>
    [Test]
    public void Regression_Bug001_LightDoesNotToggleOff()
    {
        _torch.Light();
        _torch.Light(); // was toggling to false — must stay true
        Assert.IsTrue(_torch.IsLit, "[Regression #001] Double-calling Light() must not toggle torch off.");
    }

    /// <summary>
    /// Regression: Bug #002 — IsPlayerInRange returned true at exactly the
    /// boundary distance due to strict less-than comparison.
    /// </summary>
    [Test]
    public void Regression_Bug002_BoundaryDistanceIsInRange()
    {
        _torchGO.transform.position = Vector3.zero;
        // Exactly at interactionRadius (default 2f)
        bool inRange = _torch.IsPlayerInRange(new Vector3(2f, 0f, 0f));
        Assert.IsTrue(inRange, "[Regression #002] Player at exact boundary distance must count as in range.");
    }

    /// <summary>
    /// Regression: Bug #003 — Torch state persisted across GameObject
    /// destruction cycles when using static fields.
    /// </summary>
    [Test]
    public void Regression_Bug003_NewTorchAlwaysStartsUnlit()
    {
        // Create a second fresh torch
        GameObject go2 = new GameObject("Torch2");
        go2.AddComponent<Light>();
        Torch torch2 = go2.AddComponent<Torch>();

        Assert.IsFalse(torch2.IsLit, "[Regression #003] Newly instantiated torch must always start unlit.");
        Object.DestroyImmediate(go2);
    }
}
