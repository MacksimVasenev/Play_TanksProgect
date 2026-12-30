using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SnariadScript : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}