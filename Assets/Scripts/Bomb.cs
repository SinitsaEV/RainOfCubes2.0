using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour, ISpawnable<Bomb>
{
    public event Action<Bomb, Vector3> OnDespawned;

    
    public void SetParameters()
    {
        throw new NotImplementedException();
    }
}
