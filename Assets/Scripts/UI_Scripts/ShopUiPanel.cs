using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.U2D;

public class ShopUiPanel : MonoBehaviour
{
    [System.Serializable]
    private struct AllShopIcons
    {
        [SerializeField] private string categoryName;
        public SpriteAtlas AllShopCategoryIconsAtlas;
        public SpriteAtlas[] AllShopIconsAtlases;
    }

    [SerializeField] private Button closeButton;
    [SerializeField] private HumanItemsManagementHolder playerItemsManagement;
    [SerializeField] private AllShopIcons[] allShopIconsManagement;
    [SerializeField] private Button[] shopCategoryButtons;
    [SerializeField] private Image[] shopCategoryImages;
    [SerializeField] private Button[] itemButtons;
    [SerializeField] private Image[] itemImages;
    [SerializeField] private Sprite questionMarkSprite;
    [SerializeField] private Sprite selectedIconSprite;
    [SerializeField] private Sprite notSelectedIconSprite;

    private int shopSelectedIndex = 0;
    private Sprite[] itemSpritesFromAtlas;
    private int lastCategorySelectedIndex = 0;
    private int lastItemSelectedIndex = 0;

    private void Awake()
    {
        closeButton.onClick.AddListener(() => {
            GameUiManager.Instance.OnToggleShopPanel(false);
        });

        for (int i = 0; i < shopCategoryButtons.Length; ++i)
        {
            int index = i;
            shopCategoryButtons[i].onClick.AddListener(() => { 
                OnShopCategoryButton(index);
            });
        }

        for (int i = 0; i < itemButtons.Length; ++i)
        {
            int index = i;
            itemButtons[i].onClick.AddListener(() => {
                OnChangeItem(index);
            });
        }

        lastCategorySelectedIndex = -1;
        lastItemSelectedIndex = -1;
    }

    public void OpenShop(int shopIndex)
    {
        shopSelectedIndex = shopIndex;

        InitCategoryButtons();

        OnShopCategoryButton(0);
    }

    private void InitCategoryButtons()
    {
        itemSpritesFromAtlas = new Sprite[allShopIconsManagement[shopSelectedIndex].
            AllShopCategoryIconsAtlas.
            spriteCount];

        allShopIconsManagement[shopSelectedIndex].
            AllShopCategoryIconsAtlas.
            GetSprites(itemSpritesFromAtlas);

        itemSpritesFromAtlas = itemSpritesFromAtlas.OrderBy(sprite => sprite.name).ToArray();

        for (int i = 0; i < shopCategoryButtons.Length; ++i)
        {
            if (i >= itemSpritesFromAtlas.Length)
            {
                shopCategoryButtons[i].gameObject.SetActive(false);
            }
            else
            {
                shopCategoryButtons[i].gameObject.SetActive(true);
                shopCategoryImages[i].sprite = itemSpritesFromAtlas[i];
            }
        }
    }

    private void OnShopCategoryButton(int index)
    {
        //if (lastCategorySelectedIndex == index)
        //    return;

        RemoveSelectedCategoryAndItemButton();

        shopCategoryButtons[index].GetComponent<Image>().sprite = selectedIconSprite;

        lastCategorySelectedIndex = index;

        InitItemButtons(index);

        LoadSelectedItem();
    }

    private void InitItemButtons(int categoryIndex)
    {
        //shopCategoryIndexSelected = categoryIndex;

        itemSpritesFromAtlas = new Sprite[allShopIconsManagement[shopSelectedIndex].
            AllShopIconsAtlases[categoryIndex].
            spriteCount];

        allShopIconsManagement[shopSelectedIndex].
            AllShopIconsAtlases[categoryIndex].
            GetSprites(itemSpritesFromAtlas);

        itemSpritesFromAtlas = itemSpritesFromAtlas.OrderBy(sprite => sprite.name).ToArray();

        for (int i = 0; i < itemImages.Length; ++i)
        {
            if (i > itemSpritesFromAtlas.Length - 1)
            {
                itemImages[i].sprite = questionMarkSprite;
                itemButtons[i].interactable = false;
            }
            else
            {
                // TEMP !!! PLEASE CHANGE WHEN ALL ITEMS ARE LOCKABLE (CURRENTLY ONLY GUNS)
                if(shopSelectedIndex > 0)
                {
                    itemImages[i].sprite = itemSpritesFromAtlas[i];
                    itemButtons[i].interactable = true;
                }
                else
                {
                    if(DataManager.Instance.ReturnGunLockState(i) == 1)
                    {
                        itemImages[i].sprite = itemSpritesFromAtlas[i];
                        itemButtons[i].interactable = true;
                    }
                    else
                    {
                        itemImages[i].sprite = questionMarkSprite;
                        itemButtons[i].interactable = false;
                    }
                }
            }
        }
    }

    private void LoadSelectedItem()
    {
        lastItemSelectedIndex = DataManager.Instance.ReturnPlayerDataIndexOfItems(shopSelectedIndex, lastCategorySelectedIndex);
        itemButtons[lastItemSelectedIndex].GetComponent<Image>().sprite = selectedIconSprite;
    }

    private void OnChangeItem(int index)
    {
        if (lastItemSelectedIndex == index)
            return;

        //Remove selected button from the last item
        if (lastItemSelectedIndex > -1)
            itemButtons[lastItemSelectedIndex].GetComponent<Image>().sprite = notSelectedIconSprite;

        itemButtons[index].GetComponent<Image>().sprite = selectedIconSprite;
        lastItemSelectedIndex = index;

        playerItemsManagement.OnChangePlayerItem(shopSelectedIndex, lastCategorySelectedIndex, index);
    }

    private void RemoveSelectedCategoryAndItemButton()
    {
        //Remove selected button from the item from other category
        if (lastItemSelectedIndex > -1)
        {
            itemButtons[lastItemSelectedIndex].GetComponent<Image>().sprite = notSelectedIconSprite;
            lastItemSelectedIndex = -1;
        }

        //Remove selected button from other category
        if (lastCategorySelectedIndex > -1)
        {
            shopCategoryButtons[lastCategorySelectedIndex].GetComponent<Image>().sprite = notSelectedIconSprite;
            lastCategorySelectedIndex = -1;
        }
    }
}
