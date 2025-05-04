using UnityEngine;

public class Dieoiseau : MonoBehaviour
{
    private void OnDestroy()
    {
        Quete5 quete5 = FindObjectOfType<Quete5>();
        if (quete5 != null)
        {
            quete5.OiseauDetruit();
        }
    }
}
