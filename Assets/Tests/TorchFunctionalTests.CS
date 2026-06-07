
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;


[TestFixture]
public class TorchFunctionalTests
{
    private GameObject _playerGO;
    private TorchInteraction _interaction;

    private GameObject[] _torchGOs;
    private Torch[] _torches;

    [SetUp]
    public void SetUp()
    {
        // Player
        _playerGO = new GameObject("Player");
        _playerGO.transform.position = Vector3.zero;
        _interaction = _playerGO.AddComponent<TorchInteraction>();

        // 3 torches at different positions
        Vector3[] positions = {
            new Vector3(1f,  0f, 0f),
            new Vector3(5f,  0f, 0f),  // out of range initially
            new Vector3(10f, 0f, 0f),  // out of range
        };

        _torchGOs = new GameObject[3];
        _torches  = new Torch[3];

        for (int i = 0; i < 3; i++)
        {
            _torchGOs[i] = new GameObject($"Torch_{i}");
            _torchGOs[i].AddComponent<Light>();
            _torchGOs[i].transform.position = positions[i];
            _torches[i] = _torchGOs[i].AddComponent<Torch>();
        }
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_playerGO);
        foreach (var go in _torchGOs)
            Object.DestroyImmediate(go);
    }

    [Test]
    public void Functional_PlayerLightsNearestTorch()
    {
        // Only Torch_0 is in range
        _interaction.TryInteract();
        Assert.IsTrue(_torches[0].IsLit, "Nearest in-range torch should be lit.");
        Assert.IsFalse(_torches[1].IsLit, "Out-of-range torch must stay unlit.");
        Assert.IsFalse(_torches[2].IsLit, "Out-of-range torch must stay unlit.");
    }

    [Test]
    public void Functional_LitTorchStaysLitAfterPlayerLeaves()
    {
        _interaction.TryInteract(); // light Torch_0
        // Move player far away
        _playerGO.transform.position = new Vector3(100f, 0f, 0f);
        // Torch should still be lit
        Assert.IsTrue(_torches[0].IsLit, "Torch must stay lit after player walks away.");
    }

    [Test]
    public void Functional_PlayerCanLightAllThreeTorchesSequentially()
    {
        // Light torch 0
        _interaction.TryInteract();
        Assert.IsTrue(_torches[0].IsLit);

        // Move to torch 1
        _playerGO.transform.position = _torchGOs[1].transform.position;
        _interaction.TryInteract();
        Assert.IsTrue(_torches[1].IsLit);

        // Move to torch 2
        _playerGO.transform.position = _torchGOs[2].transform.position;
        _interaction.TryInteract();
        Assert.IsTrue(_torches[2].IsLit);
    }

    [Test]
    public void Functional_NoTorchNearby_TryInteractDoesNothing()
    {
        _playerGO.transform.position = new Vector3(50f, 0f, 0f);
        Assert.DoesNotThrow(() => _interaction.TryInteract(),
            "TryInteract() must not throw when no torch is nearby.");
        foreach (var t in _torches)
            Assert.IsFalse(t.IsLit, "No torch should be lit when player is far from all.");
    }
}
