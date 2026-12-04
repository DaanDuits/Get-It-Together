using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Ignite.Input;
using Ignite.UI.CustomElements;
using System.Collections;

namespace Ignite.UI
{
    public class CreditsUI : UIBehaviour
    {
        private InputMap _inputMap;
        private RadialProgress _progress;

        private void Awake()
        {
            _inputMap = new InputMap();
            _inputMap.Player.Pause.started += OnPause;
            _inputMap.Player.Pause.performed += OnPause;
            _inputMap.Player.Pause.canceled += OnPause;


            _progress = Root.Q<RadialProgress>("progress");
            _progress.highValue = 1.5f;
            Root.Q("credits-holder").RegisterCallback<TransitionEndEvent>(OnCreditsEnd);

            StartCoroutine(WaitForNextFrame());
        }

        private void OnEnable()
        {
            _inputMap.Player.Enable();
        }

        private void OnDisable()
        {
            _inputMap.Player.Disable();
        }

        private void Update()
        {
            if (_inputMap.Player.Pause.IsPressed())
            {
                _progress.value += Time.deltaTime;
            }
        }

        private IEnumerator WaitForNextFrame()
        {
            while (true)
            {
                yield return new WaitForSeconds(0.1f);
                Root.Q("credits-holder").AddToClassList("full-credits");
                yield break;
            }
        }

        private void OnPause(InputAction.CallbackContext context)
        {
            if (context.started)
                _progress.RemoveFromClassList("hidden");

            if (context.performed)
                SceneManager.LoadScene(0);

            if (context.canceled)
            {
                _progress.AddToClassList("hidden");
                _progress.value = 0f;
            }
        }

        private void OnCreditsEnd(TransitionEndEvent evt)
        {
            Button returnButton = Root.Q<Button>("return-button");
            returnButton.clicked += () => { SceneManager.LoadScene(0); };
            returnButton.RemoveFromClassList("hidden");
        }
    }
}
