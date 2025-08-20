using System;
using UnityEngine;

public interface ISpawnable<T> where T : ISpawnable<T>
{
    event Action<T,Vector3> OnDespawned;

    public void SetParameters(float lifeTime, Vector3 position);
    public void ResetParameters();
}
