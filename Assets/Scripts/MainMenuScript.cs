using _Enemys;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

//Меню
public class MainMenuScript : MonoBehaviour
{
    private int LV_Menu = 1;

    //Вход в меню выбора уровня
    private void Start()
    {
        Time.timeScale = 1.0f;
        Enemys._enemys.Clear();
    }
    public void ToLVMenu()
    {
        SceneManager.LoadScene(LV_Menu);
    }

    //Выход из игры
    public void Exit()
    {
        Application.Quit();
    }
}