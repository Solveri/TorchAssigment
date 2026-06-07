// ============================================================
//  SMOKE TESTS
//  Basic sanity checks — does the system boot without errors?
// ============================================================
using NUnit.Framework;
using UnityEngine;

[TestFixture]
public class TorchSmokeTests
{
    [Test]
    public void Torch_CanBeInstantiated()
    {
        GameObject go = new GameObject("Torch");
        go.AddComponent<Light>();
        Torch t = go.AddComponent<Torch>();
        Assert.IsNotNull(t, "Torch component must be instantiable.");
        Object.DestroyImmediate(go);
    }

    [Test]
    public void TorchInteraction_CanBeInstantiated()
    {
        GameObject go = new GameObject("Player");
        TorchInteraction ti = go.AddComponent<TorchInteraction>();
        Assert.IsNotNull(ti, "TorchInteraction component must be instantiable.");
        Object.DestroyImmediate(go);
    }

    [Test]
    public void ThreeTorches_CanAllBeCreated()
    {
        GameObject[] torches = new GameObject[3];
        for (int i = 0; i < 3; i++)
        {
            torches[i] = new GameObject($"Torch_{i}");
            torches[i].AddComponent<Light>();
            torches[i].AddComponent<Torch>();
        }

        foreach (var go in torches)
            Assert.IsNotNull(go.GetComponent<Torch>(), "Each of 3 torches must have a Torch component.");

        foreach (var go in torches)
            Object.DestroyImmediate(go);
    }

    [Test]
    public void Torch_DefaultIsUnlit_SmokeCheck()
    {
        GameObject go = new GameObject("Torch");
        go.AddComponent<Light>();
        Torch t = go.AddComponent<Torch>();
        Assert.IsFalse(t.IsLit);
        Object.DestroyImmediate(go);
    }
}
