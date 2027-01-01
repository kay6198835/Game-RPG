using System;
using System.Collections.Generic;

namespace UIFlow
{
    /// <summary>
    /// Nguồn dữ liệu của ShopPanel. Merchant ngoài thế giới game tự gửi mình qua UIEvents.RequestShop(this),
    /// panel chỉ đọc và gọi ngược lại — không giữ tham chiếu tới object gameplay.
    /// </summary>
    public interface IShopSource
    {
        IReadOnlyList<ItemShopSO> ItemShopList { get; }

        /// <summary>Người chơi mua một món hàng. Panel gọi, source xử lý logic gameplay.</summary>
        void BuyItem(int index);
        //void SetupShop();
        void SetShop();
        void Reroll();
        int CoinCurrent { get; }
        int RerollCost { get; }
        bool CanReroll { get; }
    }
}
