using UnityEngine;

public class OnPlayerPhaseTrigger : MonoBehaviour
{
    public static event System.Action<bool, float> playerEnteredTrigger;
    [SerializeField] private float timeScale;

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            playerEnteredTrigger?.Invoke(true, timeScale);
            gameObject.SetActive(false);
        }
    }

#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        // Draw a yellow sphere at the transform's position
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, GetComponent<BoxCollider>().size);
    }
#endif
}
