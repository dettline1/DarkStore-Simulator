using UnityEngine;
using System.Collections;

public class TSDController : MonoBehaviour
{
    [Header("TSD Settings")]
    [SerializeField] private Transform tsdObject; 
    [SerializeField] private Rigidbody tsdRigidbody;
    [SerializeField] private Collider tsdCollider;

    [Header("Player References")]
    [SerializeField] private Transform playerTransform; 
    [SerializeField] private Camera playerCamera; 

    [Header("Position Settings")]
    [SerializeField] private Vector3 handOffset = new Vector3(0.3f, -0.2f, 0.4f); 
    [SerializeField] private Vector3 screenOffset = new Vector3(0f, -0.1f, 0.3f); 
    [SerializeField] private Vector3 handRotation = new Vector3(-10f, 0f, -5f); 
    [SerializeField] private Vector3 screenRotation = new Vector3(-45f, 0f, 0f); 

    [Header("Animation Settings (Future)")]
    [SerializeField] private bool useAnimation = false; 
    [SerializeField] private float animationSpeed = 5f; 

    
    private Transform handTransform;
    private Transform screenTransform;

    
    private enum TSDState
    {
        OnGround,   
        InHand,     
        AtScreen    
    }

    private TSDState currentState = TSDState.OnGround;
    private bool isPickedUp = false;

    void Start()
    {
        InitializeController();
        CreatePositionTransforms();
    }

    void Update()
    {
        HandleInput();
    }

    /// <summary>
    /// Инициализация компонентов
    /// </summary>
    private void InitializeController()
    {
        
        if (tsdObject == null)
            tsdObject = transform;

        if (tsdRigidbody == null)
            tsdRigidbody = GetComponent<Rigidbody>();

        if (tsdCollider == null)
            tsdCollider = GetComponent<Collider>();

        if (playerCamera == null)
            playerCamera = Camera.main;

        if (playerTransform == null && playerCamera != null)
            playerTransform = playerCamera.transform.parent; 

        
        if (playerTransform == null)
        {
            GameObject tempPlayer = new GameObject("TempPlayer");
            playerTransform = tempPlayer.transform;
            if (playerCamera != null)
                playerCamera.transform.SetParent(playerTransform);
            Debug.LogWarning("TSDController: Создан временный объект игрока. Замените на реальный объект игрока.");
        }
    }

    /// <summary>
    /// Создание Transform'ов для позиций руки и экрана
    /// </summary>
    private void CreatePositionTransforms()
    {
        
        GameObject handPos = new GameObject("HandTransform");
        handTransform = handPos.transform;
        handTransform.SetParent(playerCamera.transform); 
        handTransform.localPosition = handOffset;
        handTransform.localRotation = Quaternion.Euler(handRotation);

       
        GameObject screenPos = new GameObject("ScreenTransform");
        screenTransform = screenPos.transform;
        screenTransform.SetParent(playerCamera.transform);
        screenTransform.localPosition = screenOffset;
        screenTransform.localRotation = Quaternion.Euler(screenRotation);

        Debug.Log("TSDController: Созданы позиции HandTransform и ScreenTransform");
    }

    /// <summary>
    /// Обработка пользовательского ввода
    /// </summary>
    private void HandleInput()
    {
        
        if (Input.GetKeyDown(KeyCode.E) && currentState == TSDState.OnGround)
        {
            PickUpTSD();
        }

        
        if (Input.GetKeyDown(KeyCode.Q) && isPickedUp)
        {
            if (currentState == TSDState.InHand)
            {
                MoveToScreen();
            }
            else if (currentState == TSDState.AtScreen)
            {
                MoveToHand();
            }
        }
    }

    /// <summary>
    /// Подбор ТСД с земли
    /// </summary>
    private void PickUpTSD()
    {
        
        if (tsdRigidbody != null)
        {
            tsdRigidbody.isKinematic = true;
            tsdRigidbody.useGravity = false;
        }

        if (tsdCollider != null)
            tsdCollider.enabled = false;

        
        MoveToHand();

        isPickedUp = true;
        Debug.Log("TSDController: ТСД подобран");
    }

    /// <summary>
    /// Перемещение ТСД в руку
    /// </summary>
    private void MoveToHand()
    {
        if (useAnimation)
        {
            StartCoroutine(MoveToPositionCoroutine(handTransform));
        }
        else
        {
            MoveToPositionInstant(handTransform);
        }

        currentState = TSDState.InHand;
        Debug.Log("TSDController: ТСД в руке");
    }

    /// <summary>
    /// Перемещение ТСД к экрану для сканирования
    /// </summary>
    private void MoveToScreen()
    {
        if (useAnimation)
        {
            StartCoroutine(MoveToPositionCoroutine(screenTransform));
        }
        else
        {
            MoveToPositionInstant(screenTransform);
        }

        currentState = TSDState.AtScreen;
        Debug.Log("TSDController: ТСД у экрана для сканирования");
    }

    /// <summary>
    /// Мгновенное перемещение к указанной позиции
    /// </summary>
    private void MoveToPositionInstant(Transform targetTransform)
    {
        tsdObject.SetParent(targetTransform);
        tsdObject.localPosition = Vector3.zero;
        tsdObject.localRotation = Quaternion.identity;
    }

    /// <summary>
    /// Плавное перемещение к указанной позиции (для будущего использования)
    /// </summary>
    private IEnumerator MoveToPositionCoroutine(Transform targetTransform)
    {
        Vector3 startPos = tsdObject.position;
        Quaternion startRot = tsdObject.rotation;

        
        Vector3 targetPos = targetTransform.position;
        Quaternion targetRot = targetTransform.rotation;

        float journey = 0f;

        while (journey <= 1f)
        {
            journey += Time.deltaTime * animationSpeed;

            
            tsdObject.position = Vector3.Lerp(startPos, targetPos, journey);
            tsdObject.rotation = Quaternion.Lerp(startRot, targetRot, journey);

            yield return null;
        }

        
        tsdObject.SetParent(targetTransform);
        tsdObject.localPosition = Vector3.zero;
        tsdObject.localRotation = Quaternion.identity;
    }

    /// <summary>
    /// Сброс ТСД на землю (дополнительная функция)
    /// </summary>
    public void DropTSD()
    {
        if (!isPickedUp) return;

        
        tsdObject.SetParent(null);

        
        if (tsdRigidbody != null)
        {
            tsdRigidbody.isKinematic = false;
            tsdRigidbody.useGravity = true;
        }

        if (tsdCollider != null)
            tsdCollider.enabled = true;

        currentState = TSDState.OnGround;
        isPickedUp = false;

        Debug.Log("TSDController: ТСД сброшен на землю");
    }

    /// <summary>
    /// Получение текущего состояния ТСД
    /// </summary>
    public string GetCurrentState()
    {
        return currentState.ToString();
    }

    /// <summary>
    /// Включение/выключение анимации перемещения
    /// </summary>
    public void SetAnimationEnabled(bool enabled)
    {
        useAnimation = enabled;
    }

    
    void OnDrawGizmosSelected()
    {
        if (playerCamera == null) return;

        
        Gizmos.color = Color.green;
        Vector3 handWorldPos = playerCamera.transform.TransformPoint(handOffset);
        Gizmos.DrawWireSphere(handWorldPos, 0.05f);
        Gizmos.DrawLine(playerCamera.transform.position, handWorldPos);

        
        Gizmos.color = Color.blue;
        Vector3 screenWorldPos = playerCamera.transform.TransformPoint(screenOffset);
        Gizmos.DrawWireSphere(screenWorldPos, 0.05f);
        Gizmos.DrawLine(playerCamera.transform.position, screenWorldPos);
    }
}