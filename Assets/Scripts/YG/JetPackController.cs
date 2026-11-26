using UnityEngine;
using UnityEngine.UI;
using StarterAssets;
using YG;

public class JetPackController : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private ThirdPersonController playerController;

    [Header("JetPack")]
    [SerializeField] private float jetForce = 7f;
    [SerializeField] private float maxFuel = 100f;
    [SerializeField] private float fuelConsumeSpeed = 25f;
    [SerializeField] private float fuelRegenerateSpeed = 15f;
    [SerializeField] Button disabledJetPackBtn;
    [Header("UI")]
    [SerializeField] private Image fuelUiImage;
    [SerializeField] GameObject parrentFuelObject;
    [SerializeField] AudioSource jetPackAudioSource;
    [SerializeField] ParticleSystem fxFirePack;
    [SerializeField] Button jumpBtn;
    [SerializeField] Sprite enabledJetpackSprite;
    [SerializeField] Sprite exitJetPackSprtite;
    private ButtonInput inputActions;
    bool pressSpace;
    private float currentFuel;
    private bool isFlying;
    bool isAudioPlaying;

    bool isActiveToPlayerNow;

    bool isMobile;
    private void Awake()
    {
        isMobile = YG2.envir.isMobile;
        disabledJetPackBtn.onClick.AddListener(() =>{ToggleJetPack();});
    }
    private void Start()
    {
        currentFuel = maxFuel;
       
    }
    
    private void OnEnable()
    {
        if (!isMobile)
        {
            inputActions = new ButtonInput();

            inputActions.Enable();
        }
            

        disabledJetPackBtn.gameObject.SetActive(true);
        parrentFuelObject.SetActive(true);
       
    }

    private void OnDisable()
    {
        if (inputActions != null)
        {
            inputActions.Disable();
        }
    }

    private void Update()
    {
        if (!isMobile)
            pressSpace = inputActions.Player.PressSpace.IsPressed();
        else pressSpace = JetpackButton.Hold;

        Debug.Log(pressSpace);

            isFlying = pressSpace && currentFuel > 0;

        if (isFlying)
        {
            playerController.AddVerticalForce(jetForce);

            currentFuel -= fuelConsumeSpeed * Time.deltaTime;

            if (!isAudioPlaying)
            {
                jetPackAudioSource.Play();
                isAudioPlaying = true;
                fxFirePack.Play();
            }

            // топливо закончилось
            if (currentFuel <= 0)
            {
                currentFuel = 0;
                StopJetPackEffects();
            }
        }
        else
        {
            currentFuel += fuelRegenerateSpeed * Time.deltaTime;

            StopJetPackEffects();
        }

        currentFuel = Mathf.Clamp(currentFuel, 0, maxFuel);

        fuelUiImage.fillAmount = currentFuel / maxFuel;
    }
    private void StopJetPackEffects()
    {
        if (isAudioPlaying)
        {
            jetPackAudioSource.Stop();
            isAudioPlaying = false;
        }

        if (fxFirePack.isPlaying)
        {
            fxFirePack.Stop();
        }
    }
    public void DisableJetPack()
    {
        parrentFuelObject.SetActive(false);
        gameObject.SetActive(false);
    }

    public void EnableJetPack()
    {
        parrentFuelObject.SetActive(true);
        gameObject.SetActive(true);
    }

    void ToggleJetPack()
    {
        isActiveToPlayerNow = !isActiveToPlayerNow;
        if (isActiveToPlayerNow)
        {
            DisableJetPack();
            disabledJetPackBtn.image.sprite = enabledJetpackSprite;
        }
            
        else
        {
            EnableJetPack();
            disabledJetPackBtn.image.sprite = exitJetPackSprtite;
        }
    }
}