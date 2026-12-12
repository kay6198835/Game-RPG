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
        void RefreshShop();  // Cập nhật danh sách bán hàng (ví dụ: sau khi mua xong, hoặc merchant thay đổi hàng hóa)
        /// <summary>Danh sách các món hàng đang bán. Mỗi item có thể bán nhiều lần.</summary>
        IReadOnlyList<ItemShopSO> ItemShopList { get; }

        /// <summary>Người chơi mua một món hàng. Panel gọi, source xử lý logic gameplay.</summary>
        void BuyItem(ItemShopSO item);
        void SetupShop();
    }
}
