using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Security.Cryptography;

public class EnemyBeh : EnemysScript
{
    public Transform _patrol;
    public List<Transform> _patrols;
    private int _patrolsIndex = 0;
    private NavMeshAgent _AITank;
    private Transform _player;
    private bool _isPlaying = false;
    private TextMeshProUGUI healthpointText;
    private int _scenes;

    protected void UpdateTextHP()
    {
        if (healthpointText != null)
        {
            healthpointText.text = _HPenemy.ToString();
        }
    }

    public virtual void Awake()
    {
        healthpointText = GetComponentInChildren<TextMeshProUGUI>();
        UpdateTextHP();
        _scenes = SceneManager.GetActiveScene().buildIndex;
    }

    public void Start()
    {
        _AITank = GetComponent<NavMeshAgent>();
        InitializePatrols();
        ToNextPatrols();
        _player = GameObject.FindWithTag("Player").transform;
    }

    public void Update()
    {
        if (_isPlaying == false && _AITank.remainingDistance < 0.2f && !_AITank.pathPending)
        {
            ToNextPatrols();
        }

        if (_isPlaying && _player != null)
        {
            _AITank.destination = _player.position;
        }
    }

    private void InitializePatrols()
    {
        foreach (Transform child in _patrol)
        {
            _patrols.Add(child);
        }
    }

    public void ToNextPatrols()
    {
        if (_patrols.Count == 0)
        {
            return;
        }

        _AITank.destination = _patrols[_patrolsIndex].position;
        _patrolsIndex = (_patrolsIndex + 1) % _patrols.Count;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_player != null)
        {
            if (other.tag == "Player")
            {
                _AITank.destination = _player.position;
                _isPlaying = true;
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (_player != null)
        {
            if (other.tag == "Player")
            {
                ToNextPatrols();
                _isPlaying = false;
            }
        }
    }
    private void Damage()
    {
        _HPenemy -= 2;
    }

    protected void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Snaryad")
        {
            if (_scenes == 11)
            {
                Damage();
                UpdateTextHP();
            }

            else if (_scenes == 10)
            {
                Damage();
                UpdateTextHP();
            }

            else if (_scenes == 9)
            {
                Damage();
                UpdateTextHP();
            }

            else if (_scenes == 8)
            {
                Damage();
                UpdateTextHP();
            }

            else
            {
                _HPenemy -= 1;
                UpdateTextHP();
            }
        }
    }
}