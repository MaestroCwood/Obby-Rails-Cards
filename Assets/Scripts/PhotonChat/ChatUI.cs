using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ChatUI : MonoBehaviour
{
    public static ChatUI Instance;

    public TMP_InputField inputField;
    public GameObject messageObj;
    public GameObject ContentViewPort;
    public ScrollRect scrollRect;
    public ButtonInput starterAssetsInputs;

    private List<string> botNames = new List<string>()
{
    "КотикПро", "Пельмень228", "СуперНубик", "БубликКинг", "ТапокГерой",
    "ЛегоКраб", "ПончикБОСС", "ШлёпШлёп", "КекМонстр", "МалышРоблокс",
    "Дракоша", "Пикачу007", "Сахарок", "Чипсик", "Зефирка",
    "ТурбоЁж", "ГусьЛегенда", "Нубик123", "КубикРубик", "СырныйКот",
    "ПандаПупс", "Бананчик", "РофлКот", "ЛунтикPRO", "Супчик",
    "Карамелька", "БоссНубов", "ПёсикGG", "Снежок", "Вафелька"
};

    private List<string> botMessages = new List<string>()
{
    "я просто зашёл поугарать",
    "кто тут самый сильный?",
    "я нуб но стараюсь",
    "лол я упал снова",
    "это вообще реально пройти?",
    "я спрятался хаха",
    "дайте кто-нибудь помощь",
    "я выиграл случайно",
    "что происходит вообще",
    "я первый раз тут",
    "это читер или нет?",
    "я нашёл секрет",
    "погнали быстрее",
    "я просто бегаю",
    "ой я умер",
    "хаха это было смешно",
    "я не понял что делать",
    "кто со мной в команду?",
    "я тут новый",
    "это слишком легко",
    "я застрял помогите",
    "я нашёл баг",
    "вау крутая игра",
    "я опять проиграл",
    "где выход отсюда",
    "я спрятался идеально",
    "это читерство сто процентов",
    "я победил ура",
    "лол меня скинули",
    "я не ожидал этого",
    "это было неожиданно",
    "я просто жму кнопки",
    "почему так сложно",
    "я сейчас выиграю",
    "я почти прошёл",
    "кто дал ему силу",
    "я в шоке",
    "это самый лучший раунд",
    "я случайно нажал и выиграл",
    "помогите я падаю",
    "я бегу без остановки",
    "это что за место",
    "я тут навсегда",
    "я не умею играть",
    "это имба стратегия",
    "я спрятался под мостом",
    "меня никто не найдёт",
    "я опять в начале",
    "это было легко",
    "я хочу ещё раз",
    "я сломал игру кажется",
    "я не виноват честно",
    "это жесть какая-то",
    "я просто наблюдаю",
    "кто это был",
    "я не вижу ничего",
    "я лечу вниз",
    "это слишком быстро",
    "я победил случайно снова",
    "я просто тестирую",
    "где все игроки",
    "я нашёл трюк",
    "я король нубов",
    "это было эпично",
    "я снова упал",
    "я нажал всё подряд",
    "я не понимаю карту",
    "это баг или фича",
    "я стою и думаю",
    "я нашёл путь",
    "я потерялся",
    "я просто бегаю кругами",
    "это невозможно пройти",
    "я почти победил",
    "я играю первый раз",
    "я не ожидал такого",
    "я случайно выиграл",
    "я просто смотрю",
    "я упал в воду",
    "я нашёл секретку",
    "я иду вперёд",
    "я стою на месте",
    "я нажал и всё сломалось",
    "я в ловушке",
    "я бегу быстро",
    "я слишком слабый",
    "я хочу ещё катку",
    "это было легко хаха",
    "я почти там",
    "я потерял всё",
    "я играю как нуб",
    "я нашёл баг ещё раз",
    "я просто рад",
    "я не вижу игроков",
    "я выиграл без причины",
    "я в полном шоке",
    "я снова здесь",
    "я не успел",
    "я супер нубик",
    "я просто жду",
    "я люблю эту игру"
};
    void Awake()
    {
        Instance = this;

        starterAssetsInputs = new ButtonInput();
        starterAssetsInputs.Enable(); 
    }

    private void Start()
    {
        ClearMessages();          // удаляем старые сообщения, если были
        StartCoroutine(LoadMessages());
        StartCoroutine(BotChatLoop());
    }

    private void OnEnable()
    {
        inputField.onSelect.AddListener(OnInputFieldSelected);
        inputField.onDeselect.AddListener(OnInputFieldDeselected);

        //starterAssetsInputs.OnPressEnterKey += StarterAssetsInputs_OnPressEnterKey;
        starterAssetsInputs.Player.PressEnterKeySender.performed += StarterAssetsInputs_OnPressEnterKey;

    }

    

    private void OnDisable()
    {
        inputField.onSelect.RemoveListener(OnInputFieldSelected);
        inputField.onDeselect.RemoveListener(OnInputFieldDeselected);

        //starterAssetsInputs.OnPressEnterKey -= StarterAssetsInputs_OnPressEnterKey;
        starterAssetsInputs.Player.PressEnterKeySender.performed -= StarterAssetsInputs_OnPressEnterKey;
    }

    private void StarterAssetsInputs_OnPressEnterKey(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        OnSend();

        Debug.Log("PRESS ENTER!!");
    }
    public void AddMessage(string msg)
    {
        GameObject go = Instantiate(messageObj, ContentViewPort.transform);
        go.GetComponent<TextMeshProUGUI>().text = msg;

        Canvas.ForceUpdateCanvases();           // обновляем layout перед прокруткой
        scrollRect.verticalNormalizedPosition = 0f; // прокручиваем вниз
    }

    public void OnSend()
    {
        string msg = inputField.text;
        if (string.IsNullOrWhiteSpace(msg)) return;

        ChatManager.Instance.SendMessageChaT(msg);      // отправка через Photon (если нужно)
        StartCoroutine(SendMessageToDatabase(msg)); // сохраняем в БД

        inputField.text = "";
    }

    void OnInputFieldSelected(string value)
    {
        DeactivateControl();
    }

    void OnInputFieldDeselected(string value)
    {
        ActivateControl();
    }

    public void DeactivateControl()
    {
        Debug.Log("Управление отключено");
    }

    public void ActivateControl()
    {
        Debug.Log("Управление включено");
    }

    // Очистка всех сообщений из UI
    public void ClearMessages()
    {
        foreach (Transform child in ContentViewPort.transform)
        {
            Destroy(child.gameObject);
        }
    }

    // Загрузка последних сообщений из БД
    IEnumerator LoadMessages()
    {
       
        using (UnityWebRequest www = UnityWebRequest.Get("https://pixelartick.ru/chat-server/get_messages.php?chat=3"))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Failed to load messages: " + www.error);
                yield break;
            }

            string json = www.downloadHandler.text;
            Debug.Log("Messages JSON: " + json);

            // Сервер возвращает массив объектов, например:
            // [{"id":1,"username":"user","message":"Hello","created_at":"..."}]
            // Для десериализации обернём его в объект с полем "messages"
            string wrappedJson = "{\"messages\":" + json + "}";
            MessageList messageList = JsonUtility.FromJson<MessageList>(wrappedJson);

            if (messageList != null && messageList.messages != null)
            {
                foreach (var msgData in messageList.messages)
                {
                    string displayText = $"<color=green>{msgData.username}</color>: {msgData.message}";
                    // Если нужно показывать имя пользователя:
                    // string displayText = msgData.username + ": " + msgData.message;
                    AddMessage(displayText);
                }
            }
            else
            {
                Debug.LogError("Failed to parse messages JSON");
            }
        }
    }

    // Отправка сообщения на сервер для сохранения в БД
    IEnumerator SendMessageToDatabase(string message)
    {
        WWWForm form = new WWWForm();
        form.AddField("message", message);
        form.AddField("username", ChatManager.Instance.UserName);

        using (UnityWebRequest www = UnityWebRequest.Post("https://pixelartick.ru/chat-server/send_message.php?chat=3", form))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Message saved: " + www.downloadHandler.text);
            }
            else
            {
                Debug.LogError("Failed to save message: " + www.error);
            }
        }
    }

    // Классы для десериализации JSON
    [System.Serializable]
    public class MessageData
    {
        public int id;
        public string username;    // если в таблице есть поле username
        public string message;
        public string created_at;
    }

    [System.Serializable]
    public class MessageList
    {
        public MessageData[] messages;
    }

    IEnumerator BotChatLoop()
    {
        yield return new WaitForSeconds(5f); // небольшая задержка после входа

        while (true)
        {
            yield return new WaitForSeconds(30f);

            string botName = botNames[Random.Range(0, botNames.Count)];
            string message = botMessages[Random.Range(0, botMessages.Count)];

            string displayText = $"<color=orange>{botName}</color>: {message}";

            AddMessage(displayText);
        }
    }
}