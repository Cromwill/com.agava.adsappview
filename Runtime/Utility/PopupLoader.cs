using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using AdsAppView.Program;
using UnityEngine.SceneManagement;

namespace AdsAppView.Utility
{
    public class PopupLoader : MonoBehaviour
    {
        [SerializeField] private Boot _boot;
        [SerializeField] private string _startSceneName;
        [SerializeField] private Image _loadingImage;
        [SerializeField] private float _rotationSpeed;

        private IEnumerator Start()
        {
            yield return new WaitUntil(() => _boot.Constructed);

            SceneManager.LoadSceneAsync(_startSceneName);
        }

        private void Update()
        {
            _loadingImage.transform.Rotate(Vector3.back * _rotationSpeed * Time.deltaTime);
        }

        private void OnEnable()
        {
            _boot.PluginInited += OnPluginInited;
        }

        private void OnDisable()
        {
            _boot.PluginInited -= OnPluginInited;
        }

        private void OnPluginInited()
        {
            _loadingImage.gameObject.SetActive(false);
        }
    }
}
