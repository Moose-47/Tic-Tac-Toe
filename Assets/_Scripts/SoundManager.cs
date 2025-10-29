using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public GameObject playerSelect;
    public GameObject aiSelect;
    public GameObject menuButton;
    public GameObject lose;
    public GameObject tie;

    public void CreateSound(GameObject sound)
    {
        Instantiate(sound);
    }
}
