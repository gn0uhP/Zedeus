using Unity.Cinemachine;
using UnityEngine;

public class CamBorderController : MonoBehaviour
{

    private CamBorder camborder;
    private CinemachineConfiner2D confider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        confider = GetComponent<CinemachineConfiner2D>();
        camborder = FindFirstObjectByType<CamBorder>();
        confider.BoundingShape2D = camborder.GetComponent<Collider2D>();
    }

    public void updateBorder()
    {
        camborder = FindFirstObjectByType<CamBorder>();
        confider.BoundingShape2D = camborder.GetComponent<Collider2D>();
    }
}
