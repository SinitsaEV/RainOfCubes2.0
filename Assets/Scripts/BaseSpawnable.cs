using UnityEngine;

public class BaseSpawnable : MonoBehaviour
{
    private float _lifeTime;
    protected WaitForSeconds _time;
    private Rigidbody _rigidbody;
    private Renderer _renderer;
    private Transform _transform;
    private Color _default—olor;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _transform = GetComponent<Transform>();
        _renderer = GetComponent<Renderer>();

        _default—olor = _renderer.material.color;
    }

    public void SetParameters(float lifeTime, Vector3 position)
    {
        _lifeTime = lifeTime;
        _transform.position = position;
        _time = new WaitForSeconds(_lifeTime);
    }

    public virtual void ResetParameters()
    {
        _transform.rotation = Quaternion.Euler(Vector3.zero);
        _rigidbody.velocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        _renderer.material.color = _default—olor;
    }
}
