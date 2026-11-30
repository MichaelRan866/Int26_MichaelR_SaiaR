using UnityEngine;

public class LerpSequence : MonoBehaviour
{
    public GameObject[] objs;
    public float interval;
    private int index;

    private void OnEnable()
    {
        foreach(GameObject obj in objs)
            obj.SetActive(false);
        index = 0;
        EnableObj();
    }
    private void OnDisable()
    {
        CancelInvoke();
    }
    private void EnableObj()
    {
        objs[index].SetActive(true);
        index++;

        if (index < objs.Length)
            Invoke(nameof(EnableObj), interval);
    }
}
