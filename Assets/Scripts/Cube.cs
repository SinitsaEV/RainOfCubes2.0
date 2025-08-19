using System;
using System.Collections;
using UnityEngine;

public class Cube : MonoBehaviour, ISpawnable<Cube>
{
    public event Action<Cube,Vector3> OnDespawned;

    private float _lifeTime;
    private Vector3 _position;

    public void SetParameters(float lifeTime, Vector3 position)
    {
        _lifeTime = lifeTime;
        _position = position;
    }
}
