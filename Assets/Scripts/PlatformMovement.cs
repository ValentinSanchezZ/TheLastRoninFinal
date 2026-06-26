using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TheLastRonin.Player
{

public class PlatformMovement : MonoBehaviour
{
    [SerializeField] private GameObject[] PuntosRuta;
    [SerializeField] private float plataformSpeed = 2.0f;
    [SerializeField] int waypontsIndex = 0;
    
    
    void FixedUpdate()
    {
        MovePlatform();
    }

    void MovePlatform()
    {
        if (Vector3.Distance(transform.position,PuntosRuta[waypontsIndex].transform.position) < 0.1f )
        {
            waypontsIndex++;
        }
            if (waypontsIndex >= PuntosRuta.Length)
        {
            waypontsIndex = 0;
         }

        transform.position = Vector3.MoveTowards(transform.position, PuntosRuta[waypontsIndex].transform.position, plataformSpeed*Time.deltaTime);
    }
    
}
}
