using System;
using System.Collections.Generic;
using System.Linq;
using Unity.AppUI.UI;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class Bobbing : MonoBehaviour
{
    // Y-axis movement
    [SerializeField] float bobDistance = 0.2f;
    [SerializeField] float bobSpeed = 2f;
    float baseHeight;
    float randomOffset;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        System.Random rng = new System.Random();
        baseHeight = this.transform.position.y;
        randomOffset = (float)rng.NextDouble() * 2;
    }

    void FixedUpdate()
    {
        // Apply bobbing movement
        this.transform.position = new Vector3(this.transform.position.x, baseHeight + Mathf.Sin((Time.time + randomOffset) * bobSpeed) * bobDistance, this.transform.position.z);
    }
}