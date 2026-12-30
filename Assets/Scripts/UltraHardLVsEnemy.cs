using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class UltraHardLVsEnemy : EnemyBeh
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
        _HPenemy = 5;
        base.Awake();
    }
}