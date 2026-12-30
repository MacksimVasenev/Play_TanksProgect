using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EasyLVsEnemy : EnemyBeh
{
    private EnemysScript _Enemys;

    public new void Start()
    {
        _Enemys = GetComponent<EnemysScript>();
        UpdateTextHP();
        base.Start();
    }
    public override void Awake()
    {
        _HPenemy = 1;
        base.Awake();
    }
}