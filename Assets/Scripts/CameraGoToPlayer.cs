using UnityEngine;
using System.Collections;
using System.Collections.Generic;

//Здесь ввид камеры сверху.
public class CameraGoToPlayer : MonoBehaviour
{
    private Vector3 camgoplayer = new Vector3(0f, 20f, 0f);
    private Transform playerpos;

    void Start()
    {

        playerpos = GameObject.FindWithTag("Player").transform;
    }

    private void LateUpdate()
    {
        if (playerpos != null)
        {
            this.transform.position = playerpos.TransformPoint(camgoplayer);
            this.transform.LookAt(playerpos);
        }
    }
}