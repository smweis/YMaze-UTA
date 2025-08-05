using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class LockRotation : MonoBehaviour
{
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Lock rotation constraints on all axes
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }
}