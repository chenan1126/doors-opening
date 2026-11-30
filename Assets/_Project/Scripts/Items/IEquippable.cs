namespace DoorsOpening
{
    /// <summary>
    /// 工具在腰帶中被選中（可使用）或取消選中時收到通知。
    /// 掛在與 Pickupable 同一個 GameObject 上。
    /// </summary>
    public interface IEquippable
    {
        void SetEquipped(bool equipped);
    }
}
