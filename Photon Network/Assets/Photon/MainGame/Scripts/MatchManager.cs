using Photon.Pun;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MatchManager : MonoBehaviour
{
    void Start()
    {
        if (!PhotonNetwork.IsConnected)
            SceneManager.LoadScene(0);
    }
}
