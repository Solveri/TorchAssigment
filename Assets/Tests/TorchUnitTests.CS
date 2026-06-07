// ============================================================
//  UNIT TESTS  — TDD: Write these FIRST, watch them FAIL,
//  then implement Torch.cs to make them pass.
// ============================================================
using NUnit.Framework;
using UnityEngine;

[TestFixture]
public class TorchUnitTests
{
    private GameObject _go;
    private Torch _torch;

    [SetUp]
    public void SetUp()
    {
        _go = new GameObject("Torch");
        _go.AddComponent<Light>();    // required by Torch
        _torch = _go.AddComponent<Torch>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_go);
    }

    // --- TDD FAIL stage: run before Torch.Light() is implemented ---

    [Test]
    public void Torch_StartsUnlit()
    {
        Assert.IsFalse(_torch.IsLit, "Torch should not be lit on creation.");
    }

    [Test]
    public void Light_SetsIsLitTrue()
    {
        _torch.Light();
        Assert.IsTrue(_torch.IsLit, "Torch.Light() must set IsLit = true.");
    }

    [Test]
    public void Light_IsIdempotent()
    {
        _torch.Light();
        _torch.Light(); // second call should not throw or toggle
        Assert.IsTrue(_torch.IsLit, "Calling Light() twice should keep torch lit.");
    }

    [Test]
    public void IsPlayerInRange_TrueWhenClose()
    {
        _go.transform.position = Vector3.zero;
        bool inRange = _torch.IsPlayerInRange(new Vector3(1f, 0f, 0f));
        Assert.IsTrue(inRange, "Player 1 unit away should be in range (radius = 2).");
    }

    [Test]
    public void IsPlayerInRange_FalseWhenFar()
    {
        _go.transform.position = Vector3.zero;
        bool inRange = _torch.IsPlayerInRange(new Vector3(10f, 0f, 0f));
        Assert.IsFalse(inRange, "Player 10 units away should NOT be in range.");
    }
}
