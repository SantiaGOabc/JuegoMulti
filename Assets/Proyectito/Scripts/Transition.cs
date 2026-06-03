using UnityEngine;
using UnityEngine.UI;

public class Transition : MonoBehaviour
{
    Animator animator;
    Image image;

    void Start()
    {
        animator = GetComponent<Animator>();
        image = GetComponent<Image>();
        image.raycastTarget = false;
    }

    public void Transicion()
    {
        image.raycastTarget = true;
        animator.SetTrigger("Cambio");
    }
}
