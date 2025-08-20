using System;
using System.Collections;
using UnityEngine;

public class Cube : BaseSpawnable, ISpawnable<Cube>
{
    [SerializeField] private LayerMask _layerMask;
    private bool isFirstCollision = true;

    public event Action<Cube,Vector3> OnDespawned;

    private IEnumerator DeathTimerCoroutine()
    {
        yield return _time;
        OnDespawned?.Invoke(this, transform.position);
    }

    //private void OnCollisionEnter(Collision collision)
    //{
    //    StartCoroutine(DeathTimerCoroutine());
    //}

    private void OnCollisionEnter(Collision collision)
    {
        if ((_layerMask.value & (1 << collision.gameObject.layer)) != 0 && isFirstCollision)
        {
            isFirstCollision = false;
            //_renderer.material.color = _colorChanger.GetRandomColor();
            StartCoroutine(DeathTimerCoroutine());
        }
    }

}
