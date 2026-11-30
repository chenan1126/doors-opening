namespace DoorsOpening
{
    /// <summary>
    /// 可被玩家準星指到並按 E 互動的物件。
    /// </summary>
    public interface IInteractable
    {
        /// <summary>準星下方顯示的提示文字。</summary>
        string Prompt { get; }

        void Interact();
    }
}
