using UnityEngine;
using System.Collections;

public class SceneTransisi : MonoBehaviour
{
    public Animator transitionAnim;
    public float transitionTime = 1f;
    public bool IsTransitioning { get; private set; }

    public IEnumerator Transisi()
    {
        if (IsTransitioning)
        {
            yield break;
        }

        IsTransitioning = true;

        if (transitionAnim != null)
        {
            transitionAnim.SetTrigger("End");
        }

        yield return new WaitForSecondsRealtime(transitionTime);
        IsTransitioning = false;
    }
}
