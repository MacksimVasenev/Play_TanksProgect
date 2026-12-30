using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using _Enemys;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour
{
    private float speed = 7f;
    private float speedrotation = 35f;
    private Rigidbody _rb;
    private float Vspeed;
    private float Rspeed;
    private GameB _gameB;
    private int _scene;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        GameObject _gamemanager = GameObject.FindWithTag("_GameManager");
        if (_gamemanager != null)
        {
            _gameB = _gamemanager.GetComponent<GameB>();
        }

        if (_scene == 11)
        {
            speed = 13f;
            speedrotation = 40f;
        }

        _scene = SceneManager.GetActiveScene().buildIndex;
    }

    private void FormulaSpeed()
    {
        Vspeed = Input.GetAxis("Vertical");
        Rspeed = Input.GetAxis("Horizontal");
    }

    public void Update()
    {
        FormulaSpeed();
    }

    public void FixedUpdate()
    {
        Vector3 movement = transform.forward * Vspeed * speed;
        _rb.linearVelocity = new Vector3(movement.x, movement.y, movement.z);

        float turn = Rspeed * speedrotation * Time.deltaTime;
        Quaternion turnRotation = Quaternion.Euler(0f, turn, 0f);
        _rb.MoveRotation(_rb.rotation * turnRotation);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Snaryad")
        {
            if (_gameB != null)
            { 
                if (_scene == 11)
                {
                    _gameB.HP -= 2;
                }

                else if (_gameB.HP <= 0)
                {
                    Destroy(gameObject);
                }

                else
                {
                    _gameB.HP -= 1;
                }
            }
        }
    }
}