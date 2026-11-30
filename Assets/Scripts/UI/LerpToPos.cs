using UnityEngine;

public class LerpToPos : MonoBehaviour
{
    public Vector3 lerpTo;
    public Vector3 lerpFrom;
    public float lerpSpd;

    private void Update()
    {
        transform.localPosition = Vector3.Lerp(transform.localPosition, lerpTo, lerpSpd * Time.deltaTime);
    }
    private void OnEnable()
    {
        transform.localPosition = lerpFrom;
    }
    private void OnValidate()
    {
        lerpTo = transform.localPosition;
    }
}
