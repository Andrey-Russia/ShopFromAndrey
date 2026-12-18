using UnityEngine;
using StrangeGame.Shop;
using TMPro;

public sealed class InventoryPurchaseGateway : MonoBehaviour, IPurchaseGateway
{
    [SerializeField] private InventoryBootstrap _inventory;
    [SerializeField] private TMP_Text _goldText;
    [SerializeField] private int _gold = 100;

    public int Gold => _gold;

    private void Start()
    {
        RefreshGold();   
    }

    private void OnEnable()
    {
        Cookie.GetCookie += OnCookieCollected;
    }

    private void OnDisable()
    {
        Cookie.GetCookie -= OnCookieCollected;
    }

    private void OnCookieCollected()
    {
        _gold += 25;
        RefreshGold();
    }

    public PurchaseResult TryPurchase(ShopItemDefinition item)
    {
        if (_gold < item.Price)
            return PurchaseResult.NotEnoughResources;

        if (!_inventory.Model.TryAdd(new PurchasedItem(item), 1, out _))
        {
            return PurchaseResult.InventoryFull;
        }

        _gold -= item.Price;
        RefreshGold();

        return PurchaseResult.Success;
    }

    private void RefreshGold()
    {
            _goldText.text = _gold.ToString();
    }

    private class PurchasedItem : IItemDefinition
    {
        private readonly ShopItemDefinition _item;

        public PurchasedItem(ShopItemDefinition item)
        {
            _item = item;
        }

        public string ID => _item.Id;
        public string DisplayName => _item.DisplayName;
        public Sprite Icon => _item.Icon;
        public int MaxStackSize => 1;
        public bool IsStackable => false;
    }
}