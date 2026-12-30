using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiddleLVsEnemy : EnemyBeh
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
        _HPenemy = 2;
        base.Awake();
    }
}