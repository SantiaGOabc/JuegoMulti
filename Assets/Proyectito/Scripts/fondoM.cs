using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fondoM : MonoBehaviour
{
    Rigidbody2D rb;
    public float velocidad;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.left * velocidad;
    }
}
