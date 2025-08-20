using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : BaseSpawnable, ISpawnable<Bomb>
{
    public event Action<Bomb, Vector3> OnDespawned;

    private IEnumerator DeathTimerCoroutine()
    {
        yield return _time;
        OnDespawned?.Invoke(this, transform.position);
    }

    private void OnCollisionEnter(Collision collision)
    {
        StartCoroutine(DeathTimerCoroutine());
    }
}
