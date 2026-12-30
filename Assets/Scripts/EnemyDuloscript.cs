using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemyDuloscript : MonoBehaviour
{
    private bool firetoplayer = false;
    private GameObject _enemysnaryad;
    private float _Esnaryadspeed = 15f;
    private float _firetimer = 5f;
    private bool _fireattack = false;
    private float _offset = 1.0f;

    public void Start()
    {
        _enemysnaryad = Resources.Load<GameObject>("_Snaryad");
    }

    public void Update()
    {
        _firetimer -= Time.deltaTime;
        if (_firetimer <= 0f && firetoplayer)
        {
            _fireattack = true;
        }
    }

    public void FixedUpdate()
    {
        if (_fireattack)
        {
            Vector3 _spawnPosition = this.transform.position + this.transform.forward * _offset;
            GameObject _newsnaryad = Instantiate(_enemysnaryad, _spawnPosition, this.transform.rotation) as GameObject;
            Rigidbody _snaryadRB = _newsnaryad.GetComponent<Rigidbody>();
            _snaryadRB.linearVelocity = this.transform.forward * _Esnaryadspeed;
            _firetimer = 5f;
            _fireattack = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            firetoplayer = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            firetoplayer = false;
        }
    }
}