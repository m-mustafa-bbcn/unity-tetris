using UnityEngine;

public class shapeManager : MonoBehaviour
{
    [Header("Dönüş Ayarı")]
    [SerializeField] private bool donebilirmi;

    [Header("Hareket Ayarları")]
    [SerializeField] private float moveSpeed = 5f;

    public bool CanRotate => donebilirmi;

    public void SolaHareketFNC()
    {
        Move(Vector3.left);
    }

    public void SagaHareketFNC()
    {
        Move(Vector3.right);
    }

    public void YukariHareketFNC()
    {
        Move(Vector3.up);
    }

    public void AsagiHareketFNC()
    {
        Move(Vector3.down);
    }

    private void Move(Vector3 direction)
    {
        transform.position += direction * (moveSpeed * Time.deltaTime);
    }
}