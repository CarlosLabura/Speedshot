using UnityEngine;
using UnityEngine.UI;
[RequireComponent(typeof(RawImage))]
public class BlackTransition : MonoBehaviour
{
    [Min(1)] public float TransitionTime = 5f;

    // Components Needed
    private RawImage RawImage;

    private void Awake()
    {
        RawImage = GetComponent<RawImage>();
    }
    private void Start()
    {
        if (VictoryCondition.Instance.SkipCounter)
            enabled = false;

        RawImage.color = Color.black;
    }
    private void Update()
    {
        
        if (RawImage.color.a > 0)
            RawImage.color = Color.Lerp(RawImage.color, new Color(0,0,0,0), Time.deltaTime * TransitionTime);
    }
}
