using UnityEngine;

// Add an enum to represent an item's rarity.
public enum Rarity { 
    common,
    Uncommon,
    Rare
}
public class Collectable : MonoBehaviour
{
    // Add a member varible to represent each collectable's rarity. Make sure
    //      it can be tuned from the Inspector.
    [SerializeField] private Rarity _rarity = Rarity.common;
    private Collider[] _colliders;
    private Rigidbody _rigidbody;
    private GameController _gameController;

    // ------------------------------------------------------------------------
    private void Start ()
    {
        _gameController = FindFirstObjectByType<GameController>();

        _colliders = GetComponentsInChildren<Collider>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    // ------------------------------------------------------------------------
    // You might want to add parameters to this method.
    public void Collect (Transform katamariTransform)
    {
        // Set the new parent and position of the Collectable.
        // Disable all of this object's colliders.
        transform.SetParent(katamariTransform);
        transform.position = katamariTransform.position;
        // This line sets the rigidbody to kinematic so it'll stop using physics.
        // (You don't need to change this.)
        foreach (Collider collider in _colliders) {
            collider.enabled = false;
        }

        _rigidbody.isKinematic = true;

        // Tell the GameController that we collected this item.

        if (_gameController != null) {
            _gameController.CollectItem(_rarity);
        }
    }

    // ------------------------------------------------------------------------
    // You might want to add parameters to this method.
    public void Drop (Vector3 dropPosition )
    {
        // Reset this object's parent so it's no longer attached to the Katamari,
        //  and give it a new position ABOVE the Katamari sphere.
        transform.SetParent(null);
        transform.position = dropPosition;

        // Enable all of this object's colliders.
        foreach (Collider collider in _colliders)
        {
            collider.enabled = false;
        }

        // This line sets the rigidbody to kinematic so it'll start using physics again.
        // (You don't need to change this.)
        _rigidbody.isKinematic = false;
        _rigidbody.AddForce(Vector3.up * 5.0f, ForceMode.Impulse);
        // Add a force to the rigidbody to make it fly upwards.

        // Tell the UI that we removed this item.
        if (_gameController != null) {
            _gameController.RemoveItem(_rarity);
        }
    }
}