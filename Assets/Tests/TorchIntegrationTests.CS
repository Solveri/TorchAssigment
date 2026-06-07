// ============================================================
//  INTEGRATION TESTS
//  Tests Torch + TorchInteraction working together.
// ============================================================
using NUnit.Framework;
using UnityEngine;

[TestFixture]
public class TorchIntegrationTests
{
    private GameObject _playerGO;
    private TorchInteraction _interaction;
    private GameObject _torchGO;
    private Torch _torch;

    [SetUp]
    public void SetUp()
    {
        // Player at origin
        _playerGO = new GameObject("Player");
        _playerGO.transform.position = Vector3.zero;
        _interaction = _playerGO.AddComponent<TorchInteraction>();

        // Torch within interaction radius (1.5 units)
        _torchGO = new GameObject("Torch");
        _torchGO.AddComponent<Light>();
        _torchGO.transform.position = new Vector3(1.5f, 0f, 0f);
        _torch = _torchGO.AddComponent<Torch>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_playerGO);
        Object.DestroyImmediate(_torchGO);
    }

    [Test]
    public void TorchIsFoundWhenPlayerIsInRange()
    {
        Torch found = _interaction.FindNearbyTorch();
        Assert.IsNotNull(found, "TorchInteraction should detect the nearby torch.");
    }

    [Test]
    public void TryInteract_LightsTorchWhenInRange()
    {
        _interaction.TryInteract();
        Assert.IsTrue(_torch.IsLit, "Torch should be lit after TryInteract() in range.");
    }

    [Test]
    public void TryInteract_DoesNotLightTorchOutOfRange()
    {
        _playerGO.transform.position = new Vector3(50f, 0f, 0f);
        _interaction.TryInteract();
        Assert.IsFalse(_torch.IsLit, "Torch should NOT be lit when player is far away.");
    }

    [Test]
    public void AlreadyLitTorch_IsIgnoredByFindNearby()
    {
        _torch.Light();
        Torch found = _interaction.FindNearbyTorch();
        Assert.IsNull(found, "Already-lit torches should not be returned.");
    }
}
