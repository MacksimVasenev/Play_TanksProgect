using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using _Enemys;
using TMPro;

public class GameB : MonoBehaviour
{
    private int _playerHP = 3;
    public bool _gameover = false;
    public bool _gamewin = false;
    private AudioSource _audio;
    

    public int HP
    {
        get {  return _playerHP; }
        set
        {
            _playerHP = value;
            if (_playerHP <= 0)
            {
                _gameover = true;
                Time.timeScale = 0f;
            }
        }
    }

    public void WIN()
    {
        if (Enemys._enemys.Count <= 0)
        {
            _gamewin = true;
            Time.timeScale = 0f;
        }
    }

    private void RestartLevel1()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(1);
        }
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(20, 20, 150, 25), $"Здоровье: {_playerHP}");
        GUI.Label(new Rect(Screen.width / 2 - 100, Screen.height - 50, 300, 50), $"Количество врагов на уровне {Enemys._enemys.Count}");

        if (_gameover)
        {
            _audio.Stop();

            if (GUI.Button(new Rect(Screen.width / 2 - 100, Screen.height / 2 - 50, 200, 100), "Ты проиграл!"))
            {
                SceneManager.LoadScene(0);
            }
        }

        if (_gamewin)
        {
            if (_audio != null && _audio.isPlaying)
            {
                _audio.Stop();
            }

            if (GUI.Button(new Rect(Screen.width / 2 - 100, Screen.height / 2 - 50, 200, 100), "Ты победил!"))
            {
                SceneManager.LoadScene(0);
            }
        }
    }

    private void Start()
    {
        Enemys._enemys.AddRange(GameObject.FindGameObjectsWithTag("Enemy").ToList());
        if (Enemys._enemys.Count >= 8)
        {
            _playerHP = 16;
            EnemyBoss _enemyBoss = FindObjectOfType<EnemyBoss>();

            if (_enemyBoss != null)
            {
                _audio = _enemyBoss.GetComponent<AudioSource>();
            }
        }
        else if (Enemys._enemys.Count >= 5)
        {
            _playerHP = 5;
        }
    }

    private void Update()
    {
        RestartLevel1();
        WIN();
    }
}