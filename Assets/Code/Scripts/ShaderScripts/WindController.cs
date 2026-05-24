using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindController : MonoBehaviour
{

    public Material[] materials;
    public float windSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        foreach (var material in materials) 
        {
            material.SetFloat("WindSpeed", windSpeed);
        }


    }
}
