using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransitionButton : MonoBehaviour
{
    //シーン遷移ボタン && ゲームオーバー時のボタン処理

    public void GameStart()
    {
        SceneManager.LoadScene("Test_Game");
    }

    public void Title() //タイトルへ
    {
        SceneManager.LoadScene("TitleScene");
    }

    public void GameContinue() //コンテニュー
    {
        Progress.instance.isContinue = true; //コンテニューフラグをtrue
    }

    public void GameRtry() //リトライ
    {
        SceneManager.LoadScene("Test_Game");
    }
}
