using System.Collections.Generic;
using UnityEngine;

public class Katamari : MonoBehaviour
{
    [SerializeField] private AudioSource _equipAudioSource;
    [SerializeField] private AudioSource _bonkAudioSource;
    [SerializeField] private AudioSource _unequipAudioSource;
    [SerializeField] private float _radiusGrowAmount = 1.0f;
    [SerializeField] private Collider _katamariCollider;
    [SerializeField] private Transform _sphereTransform;

    // Add a member variable to represent a LIST of all of the Collectable 
    //      objects we've collected named _katamariCollection.
    // Then, uncomment the code in SetSpherePosition().
    private List<Collectable> _katamariCollection = new List<Collectable>();
    // ------------------------------------------------------------------------
    // There's probably a member variable you need to declare in a built-in
    //      Unity method that runs once, before Update starts...
    

    // ------------------------------------------------------------------------
    private void OnTriggerEnter(Collider otherCollider)
    {
        // Find the Collectable Component on the object we collided with.
        // Modify this if statement to ALSO check and make sure the Collectable
        //      actually exists, since we might collide with other kinds of objects too.
        Collectable collectable = otherCollider.GetComponent<Collectable>();

        if (collectable == null) {
            return;
        }

        if(otherCollider.bounds.extents.magnitude > _katamariCollider.bounds.extents.magnitude) {
            // Grow the SPHERE OBJECT, which should be a CHILD of the Katamari object,
            //      by _radiusGrowAmount.
            // AFTER growing the sphere, call SetSpherePosition() to update the sphere's position.

            // Add the new Collectable to our list of hit objects.


            // Tell the Collectable that we want to collect it.

            // If the object has an NPC Component, let it know about being collected
            //      by calling PickUp on the NPC.
            return;
        }
        _sphereTransform.localScale += Vector3.one * _radiusGrowAmount;
        SetSpherePosition();
        _katamariCollection.Add(collectable);

        collectable.Collect(_sphereTransform);

        NPC npc = otherCollider.GetComponentInParent<NPC>();
        if (npc != null) {
            npc.PickUp();
        }

        if (_equipAudioSource != null) {
            _equipAudioSource.Play();
        }
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter (Collision collision)
    {
        // Modify this if statement to ALSO check if we have any entries in our
        //  katamari collection.
        if(!collision.gameObject.CompareTag("Obstacle"))
        {
            // SHRINK the katamari SPHERE by _radiusGrowAmount.
            // AFTER changing its size, call SetSpherePosition() to fix its position.
            // Grab a RANDOM member of our katamari collection.
            // Generate a position to drop it at- preferably by launching it far above the katamari sphere.
            // Then, DROP that Collectable.
            // Finally, remove the entry from the _katamariCollection.
            return;
        }

        _katamariCollection.RemoveAll(Collectable => Collectable == null);

        if (_katamariCollection.Count == 0) {

            return;
        }

        _sphereTransform.localScale -= Vector3.one * _radiusGrowAmount;
        SetSpherePosition();

        int index = Random.Range(0, _katamariCollection.Count);
        Collectable collectable = _katamariCollection[index];

        Vector3 dropPosition = _sphereTransform.position + Vector3.up * 10.0f;
        collectable.Drop(dropPosition);

        _katamariCollection.RemoveAt(index);

        if (_unequipAudioSource != null) {
            _unequipAudioSource.Play();
        }

        if (_bonkAudioSource != null) {
            _bonkAudioSource.Play();
        }
    }

    // ------------------------------------------------------------------------
    // Uncomment this method by removing the /* and */ AFTER you've added the
    //      _katamariCollection member variable.
    // You don't need to code anything else in this method :)
    // This method sets up the sphere to be in the corret position in front
    //      of the player, and ensures all of the objects inside the katamari
    //      remain in its center.
    
    private void SetSpherePosition ()
    {
        // place the sphere in front of the player
        _sphereTransform.position = transform.parent.position +
                transform.parent.up * _sphereTransform.lossyScale.x/2.0f +
                transform.parent.forward * (_sphereTransform.lossyScale.x/2.0f + 1.0f);

        // move all of the katamari objects to the new katamari center
        for (int i = _katamariCollection.Count - 1; i >= 0; i--) {
            if (_katamariCollection[i] == null) {
                _katamariCollection.RemoveAt(i);
                continue;
            }
            _katamariCollection[i].transform.position = _sphereTransform.position;
        }
    }
    
}
