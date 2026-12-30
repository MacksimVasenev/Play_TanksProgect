using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using _Enemys;

public class EnemysScript : MonoBehaviour
{
    private int hpenemy;

    public int _HPenemy
    {
        get { return hpenemy; }
        set
        {
            hpenemy = value;

            if (hpenemy <= 0)
            {
                Enemys._enemys.Remove(this.gameObject);
                Destroy(this.gameObject);
            }
        }
    }
}

namespace _Enemys
{
    public class Enemys
    {
        public static List<GameObject> _enemys = new List<GameObject>();
    }
}