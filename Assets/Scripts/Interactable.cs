using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    public UnityEvent onClick;
    [Tooltip("this is just a prefab to clone")] public GameObject lmbIcon;
    public AudioClip clickSnd;
    public Vector3 lmbIconOffset;
    public string clickPromptString = "[LMB]"; // what to make the click prompt say
    [Tooltip("this is the actual object getting enabled n disabled")]
    [SerializeField] private GameObject clickPrompt;
    protected bool hovering;

    private void Start()
    {
        if (clickPrompt == null)
        {
            clickPrompt = Instantiate(lmbIcon);
            clickPrompt.transform.parent = transform;
            clickPrompt.transform.localPosition = lmbIconOffset / 100f;
            clickPrompt.transform.parent = transform.parent; // YOU MADE SOME OF THE INTERACTABLES UNEVEN IN SCALE WHICH FUCKS WITH TTHE SCALING FOR THE CHILDREN!!!!!
        }

        clickPrompt.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = clickPromptString;
    }
    private void Update()
    {
        clickPrompt.SetActive(!GameManager.menuOpen && hovering);

        if (clickPrompt.activeInHierarchy)
        {
            if (GameManager.Click.WasPressedThisFrame())
            {
                if (clickSnd)
                    AudioSource.PlayClipAtPoint(clickSnd, GameManager.cam.transform.position);
                Debug.Log("Clicked on " + gameObject.name);
                onClick.Invoke();
            }
        }
    }
    private void OnDisable()
    {
        hovering = false;
        clickPrompt.SetActive(!GameManager.menuOpen && hovering);
    }

    private void OnMouseEnter()
    {
        hovering = true;
    }
    private void OnMouseExit()
    {
        hovering = false;
    }
}
