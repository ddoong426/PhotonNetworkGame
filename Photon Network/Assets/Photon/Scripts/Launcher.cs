using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using TMPro;

public class Launcher : MonoBehaviourPunCallbacks
{
    [Header("Main")]
    public GameObject menuButtons;
    public GameObject loadingPanel;
    public TMP_Text loadingText;
    [Header("Panel")]
    public GameObject createRoomPanel;
    public TMP_InputField roomNameText;

    #region Button
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit(); // 게임을 빌드 해야지만 테스트를 할 수 있다.
    }
    #endregion
}
