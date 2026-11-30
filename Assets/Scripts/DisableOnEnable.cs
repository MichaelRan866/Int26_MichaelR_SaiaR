using UnityEngine;

public class DisableOnEnable : MonoBehaviour
{
    public GameObject[] objs;
    private bool[] ogStates;

    private void Awake()
    {
        ogStates = new bool[objs.Length];
    }
    private void OnEnable()
    {
        for (int i = 0; i < objs.Length; i++) 
        {
            ogStates[i] = objs[i].activeSelf;
            objs[i].SetActive(false);
        }
    }
    private void OnDisable()
    {
        for (int i = 0; i < objs.Length; i++)
            objs[i].SetActive(ogStates[i]);
    }
}
