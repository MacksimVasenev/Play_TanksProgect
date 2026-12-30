using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using _Enemys;

public class ButtonsLVscript : MonoBehaviour
{
    private int _LV1 = 2;
    private int _LV2 = 3;
    private int _LV3 = 4;
    private int _LV4 = 5;
    private int _LV5 = 6;
    private int _LV6 = 7;
    private int _LV7 = 8;
    private int _LV8 = 9;
    private int _LV9 = 10;
    private int _LV10 = 11;

    private void Start()
    {
        Time.timeScale = 1.0f;
        Enemys._enemys.Clear();
    }

    private int ToLV(int _LVs)
    {
        SceneManager.LoadScene(_LVs);
        return _LVs;
    }

    public void ToLV1()
    {
        ToLV(_LV1);
    }

    public void ToLV2()
    {
        ToLV(_LV2);
    }

    public void ToLV3()
    {
        ToLV(_LV3);
    }

    public void ToLV4()
    {
        ToLV(_LV4);
    }

    public void ToLV5()
    {
        ToLV(_LV5);
    }

    public void ToLV6()
    {
        ToLV(_LV6);
    }

    public void ToLV7()
    {
        ToLV(_LV7);
    }

    public void ToLV8()
    {
        ToLV(_LV8);
    }

    public void ToLV9()
    {
        ToLV(_LV9);
    }

    public void ToLV10()
    {
        ToLV(_LV10);
    }

    public void ExitToMenu()
    {
        SceneManager.LoadScene(0);
    }
}