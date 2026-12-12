using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UIElements;
namespace erezg.hauntedHouse.UI
{
    [RequireComponent(typeof(PanelRenderer))]
    public class Main : MonoBehaviour{
        [SerializeField] private float fadeDuration = 1f;
        [SerializeField] private float waitTime = 2f;

        private PanelRenderer panelRenderer;
        private VisualElement endScreen;
        private VisualElement caughtScreen;

        private VisualElement dialogePane;
        private Label speakerNameLabel;
        private Label dialogueTextLabel;


        private void Awake() {
            Debug.Log("[MainUI] Awake called. Initializing UI components.");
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
            endScreen = root.Q<VisualElement>("EndScreen");
            if(endScreen == null){
                Debug.LogError($"Main on {name} could not find the EndScreen element in the UXML. Disabling component.", this);
                enabled = false;
                return;
            }
            caughtScreen = root.Q<VisualElement>("CaughtScreen");
            if(caughtScreen == null){
                Debug.LogError($"Main on {name} could not find the CaughtScreen element in the UXML. Disabling component.", this);
                enabled = false;
                return;
            }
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
        }

        private void OnEnable(){
            Debug.Log("[MainUI] Subscribing to GameEvents.");
            GameEvents.PlayerCaught += OnPlayerCaught;
            GameEvents.PlayerEscaped += OnPlayerEscaped;
            GameEvents.ShowDialogue += OnShowDialogue;
            GameEvents.EnableDialogue += OnEnableDialogue;
            GameEvents.DisableDialogue += OnDisableDialogue;
        }

        private void OnDisable(){
            GameEvents.PlayerCaught -= OnPlayerCaught;
            GameEvents.PlayerEscaped -= OnPlayerEscaped;
            GameEvents.ShowDialogue -= OnShowDialogue;
            GameEvents.EnableDialogue -= OnEnableDialogue;
            GameEvents.DisableDialogue -= OnDisableDialogue;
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
            StartCoroutine(PlayerCaughtAnimation());

            Debug.Log("[OnPlayerCaught] caughtScreen.style.opacity = 0f.");
            
        }

        private void OnPlayerEscaped(){
            Debug.Log("Main: PlayerEscaped event received. Starting fade-in for EndScreen.");
            
            StartCoroutine(PlayerEscapedAnimation());
            Debug.Log("Main: Raising FadeScreenReset event after fade-in.");
            //TODO: Play victory tune
           
        }

        

        private void OnShowDialogue(string dialogueLine){
            Debug.Log("Main: ShowDialogue event received. Displaying dialogue.");
            Debug.Log($"dialogueLine='{dialogueLine}'");
            dialogueTextLabel.text = dialogueLine;
        }

        private void QuitGame(){
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }

        private IEnumerator PlayerCaughtAnimation(){
            yield return StartCoroutine(FadeElement(caughtScreen));
            caughtScreen.style.opacity = 0f;
            GameEvents.RaiseFadeScreenReset();
            Debug.Log("[FadeElement] Done. will exit coroutine now.");
        }

        private IEnumerator PlayerEscapedAnimation(){
            Debug.Log($"[PlayerEscapedAnimation] Started.");
            //TODO: add audio clip to play on caught and winning
            yield return StartCoroutine(FadeElement(endScreen));
            QuitGame();
        }

        private IEnumerator FadeElement(VisualElement element){
            Debug.Log($"[FadeElement] Starting fade-in coroutine for element '{element.name}' with duration {fadeDuration} seconds.");
            float elapsed = 0f;
            while (elapsed < fadeDuration){
                elapsed += Time.deltaTime;
                element.style.opacity = Mathf.Clamp01(elapsed / fadeDuration);
                yield return null;
            }
            element.style.opacity = 1f;
            GameEvents.RaiseFadeInComplete();
            yield return new WaitForSeconds(waitTime);
           
           
        }
    }
}
