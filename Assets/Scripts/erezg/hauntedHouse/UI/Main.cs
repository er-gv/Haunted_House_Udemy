using System.Collections;
using erezg.hauntedHouse.Player;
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

        private void Awake(){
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
            endScreen = root.Q<VisualElement>("EndScreen");
            caughtScreen = root.Q<VisualElement>("CaughtScreen");
            
        }

        private void OnEnable(){
            GameEvents.PlayerCaught += OnPlayerCaught;
            GameEvents.PlayerEscaped += OnPlayerEscaped;
        }

        private void OnDisable(){
            GameEvents.PlayerCaught -= OnPlayerCaught;
            GameEvents.PlayerEscaped -= OnPlayerEscaped;
        }

        private void OnPlayerCaught(){
            Debug.Log("Main: PlayerCaught event received. Starting fade-in for CaughtScreen.");
            StartCoroutine(FadeElement(caughtScreen));
        }

        private void OnPlayerEscaped(){
            Debug.Log("Main: PlayerEscaped event received. Starting fade-in for EndScreen.");
            StartCoroutine(FadeElement(endScreen));
        }

        private IEnumerator FadeElement(VisualElement element){
            float elapsed = 0f;
            while (elapsed < fadeDuration){
                elapsed += Time.deltaTime;
                element.style.opacity = Mathf.Clamp01(elapsed / fadeDuration);
                yield return null;
            }
            element.style.opacity = 1f;
            GameEvents.RaiseFadeInComplete();
            yield return new WaitForSeconds(waitTime);
            element.style.opacity = 0f;
            GameEvents.RaiseFadeScreenReset();
        }
    }
}
