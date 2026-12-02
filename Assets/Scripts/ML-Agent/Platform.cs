using UnityEngine;

public class Platform : MonoBehaviour
{
    [SerializeField]
    private Platform nextPlatform;

    public Vector2 NextPlatformPosition
    {
        get
        {
            if (nextPlatform == null)
                return Vector2.zero;

            return nextPlatform.transform.position;
        }
    }

    public bool HasNextPlatform => nextPlatform != null;
}