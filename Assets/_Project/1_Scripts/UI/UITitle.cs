using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class UITitle : MonoBehaviour, IEventListener
{
    [SerializeField] private Slider loadingBar;
    
    [SerializeField] private Button gameStartButton;

    [SerializeField] private GameObject signInButtonGroup;
    [SerializeField] private Button googleButton;
    [SerializeField] private Button appleButton;
    [SerializeField] private Button guestButton;
    
    private bool isGameStartClicked;

    private void Awake()
    {
        SubscribeEvents();
        gameStartButton.gameObject.SetActive(false);
        signInButtonGroup.SetActive(false);
        isGameStartClicked = false;
    }

    private void OnDestroy()
    {
        UnsubscribeEvents();
    }

    public void SubscribeEvents()
    {
        EventManager.Subscribe<float>(GameEventType.GameInitializeProgress, UpdateLoadingBar);
        EventManager.Subscribe(GameEventType.GameInitializeCompleted, CompleteInitialization);
        
        gameStartButton.onClick.AddListener(OnClikStartGameButton);
        googleButton.onClick.AddListener(OnClickGoogleSignInButton);
        appleButton.onClick.AddListener(OnClickAppleSignInButton);
        guestButton.onClick.AddListener(OnClickGuestSignInButton);
        GoogleSignInManager.OnSignInSuccess += ActiveGameStartButton;
    }

    public void UnsubscribeEvents()
    {
        guestButton.onClick.RemoveAllListeners();
        appleButton.onClick.RemoveAllListeners();
        googleButton.onClick.RemoveAllListeners();
        GoogleSignInManager.OnSignInSuccess -= ActiveGameStartButton;
        gameStartButton.onClick.RemoveAllListeners();
        
        EventManager.Unsubscribe(GameEventType.GameInitializeCompleted, CompleteInitialization);
        EventManager.Unsubscribe<float>(GameEventType.GameInitializeProgress, UpdateLoadingBar);
    }

    private void UpdateLoadingBar(float progress)
    {
        loadingBar.value = progress;
    }
    
    private void CompleteInitialization()
    {
        if (FirebaseManager.Instance.IsSignedIn)
        {
            signInButtonGroup.SetActive(false);
            gameStartButton.gameObject.SetActive(true);
        }
        else
        {
            ActiveSignInButton();
        }
    }

    private void ActiveSignInButton()
    {
        gameStartButton.gameObject.SetActive(false);
        signInButtonGroup.SetActive(true);
        googleButton.gameObject.SetActive(true);
        guestButton.gameObject.SetActive(true);
#if UNITY_IOS
        appleButton.gameObject.SetActive(true);
#endif
    }

    private void ActiveGameStartButton(string idToken)
    {
        gameStartButton.gameObject.SetActive(true);
        
        CDebug.Log($"[Auth] Success! ID Token received: {idToken.Substring(0, 15)}...");
        // Send this ID token to your backend server or custom authentication provider
    }

    private void OnClikStartGameButton()
    {
        if (!isGameStartClicked)
        {
            isGameStartClicked = true;
            SceneLoadManager.Instance.LoadSceneAsync(SceneType.LobbyScene).Forget();
        }
    }

    private void OnClickGoogleSignInButton()
    {
        GoogleSignInManager.Instance.StartSignIn();
    }
    
    private void OnClickAppleSignInButton()
    {
        //FirebaseManager.Instance.
        CDebug.Log($"[UITitle] 애플 로그인 버튼");
    }
    
    private void OnClickGuestSignInButton()
    {
        FirebaseManager.Instance.SignInAnonymouslyAsync().Forget();
    }
}
