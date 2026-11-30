using UnityEngine;

namespace DoorsOpening
{
    /// <summary>
    /// 電梯內牆上的開關門按鈕：門關著（或正在關）就開，反之就關。
    /// 需要 Collider 才能被準星射線打到。
    /// </summary>
    public class ElevatorButton : MonoBehaviour, IInteractable
    {
        [SerializeField] private ElevatorDoor _door;

        public string Prompt => _door != null && _door.IsOpening ? "關門" : "開門";

        public void Interact()
        {
            if (_door == null) return;

            if (_door.IsOpening) _door.Close();
            else _door.Open();
        }
    }
}
