using System;
using Cysharp.Threading.Tasks;
using Firebase.Auth;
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
        GoogleSignInManager.OnSignInSuccess += OnGoogleSignInSuccess;

        gameStartButton.onClick.AddListener(OnClickStartGameButton);
        googleButton.onClick.AddListener(OnClickGoogleSignInButton);
        appleButton.onClick.AddListener(OnClickAppleSignInButton);
        guestButton.onClick.AddListener(OnClickGuestSignInButton);
    }

    public void UnsubscribeEvents()
    {
        guestButton.onClick.RemoveAllListeners();
        appleButton.onClick.RemoveAllListeners();
        googleButton.onClick.RemoveAllListeners();
        gameStartButton.onClick.RemoveAllListeners();

        EventManager.Unsubscribe(GameEventType.GameInitializeCompleted, CompleteInitialization);
        EventManager.Unsubscribe<float>(GameEventType.GameInitializeProgress, UpdateLoadingBar);
        GoogleSignInManager.OnSignInSuccess -= OnGoogleSignInSuccess;
    }

    private void UpdateLoadingBar(float progress)
    {
        loadingBar.value = progress;
    }

    /// <summary>
    /// 게임 초기화 완료 시, 실행
    /// </summary>
    private void CompleteInitialization()
    {
        if (FirebaseManager.Instance.IsSignedIn)
        {
            signInButtonGroup.SetActive(false);
            gameStartButton.gameObject.SetActive(true);
        }
        else
        {
            gameStartButton.gameObject.SetActive(false);
            signInButtonGroup.SetActive(true);
            googleButton.gameObject.SetActive(true);
            guestButton.gameObject.SetActive(true);
#if UNITY_IOS
            appleButton.gameObject.SetActive(true);
#endif
        }
    }

    private void OnClickStartGameButton()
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
        SignInAsync(FirebaseManager.Instance.SignInAnonymouslyAsync).Forget();
    }

    private void OnGoogleSignInSuccess(string idToken)
    {
        SignInAsync(() => FirebaseManager.Instance.SignInWithGoogleAsync(idToken)).Forget();
    }

    /// <summary>
    /// 로그인 후 플레이어 데이터 초기화, 성공 시 게임 시작 버튼 표시
    /// </summary>
    private async UniTaskVoid SignInAsync(Func<UniTask<FirebaseUser>> signIn)
    {
        signInButtonGroup.SetActive(false);

        var user = await signIn();
        if (user == null)
        {
            signInButtonGroup.SetActive(true);
            return;
        }

        await GameManager.Instance.InitializePlayerDataAsync();
        CompleteInitialization();
    }
}