using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Duloscript : MonoBehaviour
{
    private GameObject _snaryad;
    private float _snaryadspeed = 15f;
    private float offset = 1.0f;
    private float firetimer = 3f;
    private bool _canShoot = false;

    public void Start()
    {
        _snaryad = Resources.Load<GameObject>("_Snaryad");
    }

    public void Update()
    {
        firetimer -= Time.deltaTime;
        if (firetimer <= 0f && Input.GetKeyDown(KeyCode.Space))
        {
            _canShoot = true;
        }
    }

    public void FixedUpdate()
    {
            if (_canShoot)
            {
                Vector3 spawnPosition = this.transform.position + this.transform.forward * offset;
                GameObject newsnaryad = Instantiate(_snaryad, spawnPosition, this.transform.rotation) as GameObject;
                Rigidbody snaryadRB = newsnaryad.GetComponent<Rigidbody>();
                snaryadRB.linearVelocity = this.transform.forward * _snaryadspeed;
                firetimer = 3f;
                _canShoot = false;
            }
    }

    private void OnGUI()
    {
        int displaytime = Mathf.CeilToInt(Mathf.Max(0f, firetimer));
        GUI.Box(new Rect(20, 50, 150, 25), $"Перезарядка {displaytime} с");
    }
}