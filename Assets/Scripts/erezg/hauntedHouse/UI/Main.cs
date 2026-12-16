using System.Collections;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
namespace erezg.hauntedHouse.UI
{
    [RequireComponent(typeof(PanelRenderer))]
    [RequireComponent(typeof(AudioSource))]
    public class Main : MonoBehaviour{
        [SerializeField] private float fadeDuration = 1f;
        [SerializeField] private float waitTime = 2f;

//[SerializeField] private AudioSource audioSource;

        private PanelRenderer panelRenderer;
        private VisualElement endScreen;
        private VisualElement caughtScreen;

        private VisualElement dialogePane;
        private Label speakerNameLabel;
        private Label dialogueTextLabel;

        private List<Button> quitButtons;
        private List<Button> retryButtons;
        private Button nextLevelButton;


        //private AudioClip escapeClip;
        //private AudioClip caughtClip;
    

        private void Awake() {
            Debug.Log("[MainUI] Awake called. Initializing UI components.");
            
            
            /*audioSource = GetComponent<AudioSource>();
            if (audioSource == null){
                Debug.LogError($"Main on {name} needs an AudioSource component. Disabling component.", this);
                enabled = false;
                return;
            }*/
            panelRenderer = GetComponent<PanelRenderer>();
            if (panelRenderer == null){
                Debug.LogError($"Main on {name} needs a PanelRenderer component. Disabling component.", this);
                enabled = false;
                return;
            }
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        private void OnDestroy(){
            if (panelRenderer == null) return;
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        }

        private void OnUIReload(PanelRenderer renderer, VisualElement root, int version){
            Debug.Log($"[MainUI] OnUIReload called. Version={version}");
            endScreen = root.Q<VisualElement>("WonPanel");
            if(endScreen == null){
                Debug.LogError($"Main on {name} could not find the EndScreen element in the UXML. Disabling component.", this);
                enabled = false;
                return;
            }
            caughtScreen = root.Q<VisualElement>("CaughtPanel");
            if(caughtScreen == null){
                Debug.LogError($"Main on {name} could not find the CaughtScreen element in the UXML. Disabling component.", this);
                enabled = false;
                return;
            }
            caughtScreen.style.display = DisplayStyle.None;

            dialogePane = root.Q<VisualElement>("DialogueContainer");
            if(endScreen == null || caughtScreen == null || dialogePane == null){
                Debug.LogError($"Main on {name} could not find one or more required UI elements in the UXML. Disabling component.", this);
                enabled = false;
                return;
            }
            speakerNameLabel = root.Q<Label>("CharacterName");
            if(speakerNameLabel == null){
                Debug.LogError($"Main on {name} could not find the CharacterName label in the UXML. Disabling component.", this);
                enabled = false;
                return;
            }
            dialogueTextLabel = root.Q<Label>("DialogueText");
            if(dialogueTextLabel == null){
                Debug.LogError($"Main on {name} could not find the DialogueText label in the UXML. Disabling component.", this);
                enabled = false;
                return;
            }
            

            quitButtons = root.Query<Button>(className: "ExitLevel").ToList();
            if(quitButtons.Count == 0){
                Debug.LogError($"Main on {name} could not find any ExitLevel buttons in the UXML. Disabling component.", this);
                enabled = false;
                return;
            }
            foreach (Button button in quitButtons){
                button.clicked += QuitGame;
            }

            retryButtons = root.Query<Button>(className: "ReplayButton").ToList();
            if(retryButtons.Count == 0){
                Debug.LogError($"Main on {name} could not find any ReplayButton buttons in the UXML. Disabling component.", this);
                enabled = false;
                return;
            }
            foreach (Button button in retryButtons){
                button.clicked += OnReplayLevel;
            }

            nextLevelButton = root.Q<Button>("NextLevelButton");
            if(nextLevelButton == null){
                Debug.LogError($"Main on {name} could not find the NextLevelButton in the UXML. Disabling component.", this);
                enabled = false;
                return; 
            } 
            nextLevelButton.clicked += OnLoadNextLevel;   
            
            

            Debug.Log(nextLevelButton == null ? "[MainUI] nextLevelButton is null." : "[MainUI] nextLevelButton is not null.");
            
        }

        private void OnEnable(){
            Debug.Log("[MainUI] Subscribing to GameEvents.");
            GameEvents.PlayerCaught += OnPlayerCaught;
            GameEvents.PlayerEscaped += OnPlayerEscaped;
            GameEvents.ShowDialogue += OnShowDialogue;
            GameEvents.EnableDialogue += OnEnableDialogue;
            GameEvents.DisableDialogue += OnDisableDialogue;
            //caughtClip = Resources.Load<AudioClip>("Assets/Art/Audio/SFXLose.wav");
            //escapeClip = Resources.Load<AudioClip>("Assets/Art/Audio/SFXWin.wav");
            
        }

        private void OnDisable(){
            GameEvents.PlayerCaught -= OnPlayerCaught;
            GameEvents.PlayerEscaped -= OnPlayerEscaped;
            GameEvents.ShowDialogue -= OnShowDialogue;
            GameEvents.EnableDialogue -= OnEnableDialogue;
            GameEvents.DisableDialogue -= OnDisableDialogue;
            //audioSource.Stop();
            //Resources.UnloadAsset(caughtClip);
            //Resources.UnloadAsset(escapeClip);
            foreach (Button button in quitButtons){
                button.clicked -= QuitGame;
            }
            foreach (Button button in retryButtons){
                button.clicked -= OnReplayLevel;
            }   
            retryButtons.Clear();
            quitButtons.Clear();
        }

        private void OnEnableDialogue(string initialLine, string speakerName, Color textColor){
            dialogePane.style.display = DisplayStyle.Flex;
            speakerNameLabel.text = speakerName;
            dialogueTextLabel.text = initialLine;
            dialogueTextLabel.style.color = textColor;  
        }

        private void OnDisableDialogue(){
            Debug.Log("[MainUI] Dialogue disabled.");
            dialogePane.style.display = DisplayStyle.None;
        }

        private void OnPlayerCaught(){
            Debug.Log("[OnPlayerCaught] PlayerCaught event received. Starting fade-in for CaughtScreen.");
            caughtScreen.style.display = DisplayStyle.Flex;
            caughtScreen.style.opacity = 0f;
            StartCoroutine(FadeElement(caughtScreen));

            Debug.Log("[OnPlayerCaught] caughtScreen.style.opacity = 0f.");
            
        }

        private void OnPlayerEscaped(){
            Debug.Log("Main: PlayerEscaped event received. Starting fade-in for EndScreen.");
            endScreen.style.display = DisplayStyle.Flex;
            endScreen.style.opacity = 0f;
            StartCoroutine(FadeElement(endScreen));
            Debug.Log("Main: Raising FadeScreenReset event after fade-in.");
            //TODO: Play victory tune
           
        }

        private void OnShowDialogue(string dialogueLine){
            Debug.Log("Main: ShowDialogue event received. Displaying dialogue.");
            Debug.Log($"dialogueLine='{dialogueLine}'");
            dialogueTextLabel.text = dialogueLine;
        }

        private void OnReplayLevel(){
            Debug.Log("Main: ReplayLevel event received. Reloading the current level.");
            GameEvents.RaiseReplayLevel();
            caughtScreen.style.display = DisplayStyle.None;
            endScreen.style.display = DisplayStyle.None;
            caughtScreen.style.opacity = 0f;            
            endScreen.style.opacity = 0f;
        }

        private void OnLoadNextLevel(){
            QuitGame();
            /*Debug.Log("Main: NextLevel event received. Loading the next level.");
            int sc = SceneManager.sceneCount;
            int idx = SceneManager.GetActiveScene().buildIndex;
            Debug.Log($"Main: Current scene index is {idx}. Total scenes in build settings: {sc}.");
            if(idx + 1 >= sc){
                Debug.Log("Main: No more levels to load. Quitting game.");
                QuitGame();
                return;
            }
            Debug.Log($"Main: Loading next level with build index {idx+1}.");
            SceneManager.LoadScene(idx + 1);
            */
        }
    
        private void QuitGame(){
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }



        private IEnumerator FadeElement(VisualElement element){
            Debug.Log($"[FadeElement] Starting fade-in coroutine for element '{element.name}' with duration {fadeDuration} seconds.");
            GameEvents.RaiseRespawnPlayer();
            float elapsed = 0f;
            //audioSource.Play();
            while (elapsed < fadeDuration){
                elapsed += Time.deltaTime;
                element.style.opacity = Mathf.Clamp01(elapsed / fadeDuration);
                yield return null;
            }
            element.style.opacity = 1f;
           
            //yield return new WaitForSeconds(waitTime);         
        }
    }
}
