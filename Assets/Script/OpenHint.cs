using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class OpenHint : MonoBehaviour
{
    //ヒントを押した時にヒントテキストを表示する

    //メニュー画面の項目表示

    private ItemManager _itemManager;

    void Start()
    {
        _itemManager = FindObjectOfType<ItemManager>();
    }

    public void OnHint()
    {
        _itemManager.itemHintText.enabled = true;
        _itemManager.itemHintButton.enabled = false;
    }

    public void OfHint()
    {
        _itemManager.itemHintText.enabled = false;
        _itemManager.itemHintButton.enabled = true;
    }

    public void OnHand()
    {
        _itemManager.isHand = true;
        //_itemManager.handItemText.enabled = false;
        //_itemManager.nohandItemText.enabled = false;
        _itemManager.orGetNoGetText.SetActive(false);

        SEManager.instance.SEPlay(6);
    }

    public void OfHand()
    {
        _itemManager.isHand = false;
        //_itemManager.handItemText.enabled = false;
        //_itemManager.nohandItemText.enabled = false;
        _itemManager.orGetNoGetText.SetActive(false);

        SEManager.instance.SEPlay(6);
    }

    public void MenuItemOpen() //メニュー画面から入手アイテムを表示
    {
        _itemManager.ItemShow();
        Progress.instance.isAllItem = true;
        Progress.instance.returnTextItem.enabled = true;

        SEManager.instance.SEPlay(6);
    }

    public void MenuItemClose() //メニュー画面から入手アイテムを非表示
    {
        _itemManager.ItemShow();
        Progress.instance.isAllItem = false;
        Progress.instance.returnTextItem.enabled = false;

        SEManager.instance.SEPlay(6);
    }

    public void MenuManualOpen() //メニュー画面から操作説明を表示
    {
        Progress.instance.isManual = true;
        Progress.instance.returnTextManual.enabled = true;
        Progress.instance.sousaObjs.SetActive(true);

        SEManager.instance.SEPlay(6);
    }

    public void MenuManualClose() //メニュー画面から操作説明を非表示
    {
        Progress.instance.isManual = false;
        Progress.instance.returnTextManual.enabled = false;
        Progress.instance.sousaObjs.SetActive(false);

        SEManager.instance.SEPlay(6);
    }
}
