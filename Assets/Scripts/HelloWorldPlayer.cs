using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace HelloWorld
{
    public class HelloWorldPlayer : NetworkBehaviour
    {
        private InputSystem_Actions inputActions;
        private InputSystem_Actions.PlayerActions playerActions;
        private CharacterController characterController;
        private MeshRenderer meshRenderer;
        public NetworkVariable<Vector3> Position = new NetworkVariable<Vector3>();
        public NetworkVariable<Color> ObjectColor = new NetworkVariable<Color>();
        Vector3 moveDirection;
        public float moveSpeed;
        private void Awake()
        {
            inputActions = new InputSystem_Actions();
            playerActions = inputActions.Player;
            characterController = GetComponent<CharacterController>();
            meshRenderer = GetComponent<MeshRenderer>();
        }
        private void OnEnable()
        {
            playerActions.Enable();
        }
        private void OnDisable()
        {
            playerActions.Disable();
        }
        public override void OnNetworkSpawn()
        {
            ObjectColor.OnValueChanged += OnPlayerColorChanged;

            if (meshRenderer != null)
                meshRenderer.material.color = ObjectColor.Value;
            //if (IsOwner)
            //{
            //    StartRpc();
            //}
            if (IsOwner)
            {
                // Запрашиваем позицию спавна у сервера
                StartRpc();
                ColorRpc();
            }
            else
            {
                // Не-владельцы сразу становятся на синхронизированную позицию
                //transform.position = Position.Value;
            }
        }
        public override void OnNetworkDespawn()
        {
            ObjectColor.OnValueChanged -= OnPlayerColorChanged;
        }
        [Rpc(SendTo.Server)]
        private void ColorRpc() 
        {
            Color newColor = GameManager.Instance.changeColor();
            Debug.Log(newColor);
            ObjectColor.Value = newColor;
            meshRenderer.material.color = newColor;
        }
        private void OnPlayerColorChanged(Color oldColor, Color newColor)
        {
            if (meshRenderer != null)
                meshRenderer.material.color = newColor;
        }
        [Rpc(SendTo.Server)]
        private void StartRpc() 
        {
            //if (IsServer)
            //{
            //    Position.Value = new Vector3(-10f, 1f, -5.5f);
            //    Debug.Log("Server");
            //}
            //else 
            //{
            //    Position.Value = new Vector3(10f, 1f, -5.5f);
            //    Debug.Log("Client");
            //}
            // Сервер получает позицию из GameManager
            Debug.Log("sosal");
            Vector3 spawnPos = GameManager.Instance.GetNextSpawnPosition();
            Debug.Log(spawnPos);
            Position.Value = spawnPos;          // Обновляем NetworkVariable
            Debug.Log(Position.Value);
            //transform.position = spawnPos;      // Сразу применяем на сервере
            characterController.enabled = false;
            transform.position = spawnPos;
            characterController.enabled = true;
        }

        public void Move()
        {
            SubmitPositionRequestRpc();
        }

        [Rpc(SendTo.Server)]
        private void MoveInputRpc(Vector2 input, RpcParams rpcParams = default) 
        {
            
            moveDirection = transform.forward * input.y + transform.right * input.x;
            //transform.position += moveDirection * moveSpeed * Time.deltaTime;
            //Position.Value += moveDirection * moveSpeed * Time.deltaTime;
            characterController.Move(moveDirection * moveSpeed * Time.deltaTime);
            Position.Value = transform.position;
            Debug.Log(Position.Value);
            Debug.Log("двинулся");
        }

        [Rpc(SendTo.Server)]
        private void SubmitPositionRequestRpc(RpcParams rpcParams = default)
        {
            var randomPosition = GetRandomPositionOnPlane();
            transform.position = randomPosition;
            Position.Value = randomPosition;
        }

        static Vector3 GetRandomPositionOnPlane()
        {
            return new Vector3(Random.Range(-3f, 3f), 1f, Random.Range(-3f, 3f));
        }

        private void Update()
        {
            transform.position = Position.Value;

            if (IsOwner)
            {
                Debug.Log(Position.Value);
                Debug.Log("ща двинусь");
                MoveInputRpc(playerActions.Move.ReadValue<Vector2>());
                //Debug.Log(playerActions.Move.ReadValue<Vector2>());
            }
            //transform.position = Position.Value;
            ////Debug.Log(inputActions.Move.ReadValue<Vector2>());                      
        }
        private void Start()
        {
            Debug.Log(ObjectColor.Value);
            meshRenderer.material.color = ObjectColor.Value;
        }

    }
}
