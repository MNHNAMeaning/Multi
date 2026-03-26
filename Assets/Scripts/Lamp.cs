using HelloWorld;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class Lamp : NetworkBehaviour
{
    [SerializeField] private Renderer lampRenderer;      // визуальный элемент лампы
    [SerializeField] private string interactionButton = "Interact"; // ось в Input Manager
    [SerializeField] private float interactionRange = 2f; // радиус действия
    InputAction interactAction;

    public NetworkVariable<Color> LampColor = new NetworkVariable<Color>(Color.white);

    private void Start()
    {
        interactAction = InputSystem.actions.FindAction("Interact");
        if (lampRenderer == null)
            lampRenderer = GetComponent<Renderer>();

        lampRenderer.material.color = LampColor.Value;
    }

    private void Update()
    {
        // Обновляем визуал, если цвет изменился
        if (lampRenderer.material.color != LampColor.Value)
        {
            lampRenderer.material.color = LampColor.Value;
        }
    }

    // Вариант с триггером: на объекте лампы должен быть Collider, включённый как IsTrigger
    private void OnTriggerStay(Collider other)
    {
        // Проверяем, что в триггер зашёл игрок
        HelloWorldPlayer player = other.GetComponent<HelloWorldPlayer>();
        if (player == null) return;

        // Только локальный игрок (владелец) может отправлять запрос на включение
        if (!player.IsOwner) return;

        // Проверяем нажатие кнопки взаимодействия
        if (interactAction.IsPressed())
        {
            // Отправляем RPC на сервер с цветом этого игрока
            ChangeLampColorServerRpc(player.ObjectColor.Value);
        }
    }

    [ServerRpc(RequireOwnership = false)] // разрешаем вызов от любого клиента
    private void ChangeLampColorServerRpc(Color newColor)
    {
        LampColor.Value = newColor;
    }
}