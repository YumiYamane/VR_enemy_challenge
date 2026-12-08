using UnityEngine;

public class bullet : MonoBehaviour
{
    [SerializeField] private Transform _shootingPoint;
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private float _shootingForce;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip shot;
    
    public void Shoot() 
    {
        GameObject bulletInstance = Instantiate(_bulletPrefab, _shootingPoint.position, _shootingPoint.rotation);
        Rigidbody bulletRigidbody = bulletInstance.GetComponent<Rigidbody>();
        bulletRigidbody.AddForce(_shootingPoint.forward * _shootingForce);
        audioSource.PlayOneShot(shot, 2f);
    }
}
