using Powerfish.CoreSystem.CoreComponents;
using UnityEngine;

namespace Powerfish.UIManagement.Elements
{
    public class StarLevelDashboardUI : MonoBehaviour
    {
        [SerializeField] private GameObject[] starIconImageObjects;
        [SerializeField] private Vector3 offset = new Vector3(0, -1.25f, 0);

        private int currentStarLevel = 1;

        private UnityEngine.Transform characterTransform;
        private MergeRegistrar mergeRegistrar;

        private Camera _mainCamera;

        private Camera MainCamera
        {
            get
            {
                if (_mainCamera == null)
                {
                    _mainCamera = FindAnyObjectByType<Camera>();
                }
                return _mainCamera;
            }
            set
            {
                _mainCamera = value;
            }
        }
        public void Initialize(GameObject entity, MergeRegistrar registrar)
        {
            // Unsubscribe from old mergeRegistrar if it exists (for pooled objects)
            if (mergeRegistrar != null)
            {
                mergeRegistrar.OnStarLevelChanged -= UpdateStarLevel;
            }

            mergeRegistrar = registrar;
            characterTransform = entity.transform;
            MainCamera = Camera.main;

            if (mergeRegistrar != null)
            {
                mergeRegistrar.OnStarLevelChanged += UpdateStarLevel;
                UpdateStarLevel(mergeRegistrar);
            }
        }

        private void UpdateStarLevel(MergeRegistrar registrar)
        {
            currentStarLevel = registrar.StarLevel;
            
            for (int i = 0; i < starIconImageObjects.Length; i++)
            {
                if (starIconImageObjects[i] != null)
                {
                    starIconImageObjects[i].SetActive(i < currentStarLevel);
                }
            }
        }


        private void Update()
        {
            if (characterTransform != null && MainCamera != null)
            {
                Vector3 worldPosition = characterTransform.position + offset;
                transform.position = worldPosition;
            }
        }

        private void OnDestroy()
        {
            if (mergeRegistrar != null)
            {
                mergeRegistrar.OnStarLevelChanged -= UpdateStarLevel;
            }
        }
    }
}
