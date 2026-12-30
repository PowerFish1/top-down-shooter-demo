using Powerfish.ClassSystem;
using Powerfish.ObjectPoolSystem;
using Powerfish.UIManagement.Elements;
using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.UIManagement.Controllers
{
    public class ClassesPanelController : MonoBehaviour
    {
        [SerializeField] private ClassDashboardUI classDashboardUIPrefab;
        [field: SerializeField] public ClassDescriptionPopupUI ClassDescriptionPopupUI { get; private set; }

        private Dictionary<D_ClassEffect, ClassDashboardUI> activeClassUIs = new Dictionary<D_ClassEffect, ClassDashboardUI>();

        private void Start()
        {
            ClassTracker.Instance.OnClassCountChanged += HandleClassCountChanged;
            
            InitializeExistingClasses();
        }

        private void InitializeExistingClasses()
        {
            if (ClassTracker.Instance == null) return;

            var allClassCounts = ClassTracker.Instance.GetAllClassCounts();
            foreach (var kvp in allClassCounts)
            {
                if (kvp.Value > 0)
                {
                    CreateClassInformationUI(kvp.Key, kvp.Value);
                }
            }
        }

        private void HandleClassCountChanged(D_ClassEffect classData, int newCount)
        {
            if (newCount > 0)
            {
                if (!activeClassUIs.ContainsKey(classData))
                {
                    CreateClassInformationUI(classData, newCount);
                }
                else
                {
                    activeClassUIs[classData].UpdateClassCount(newCount);
                }
            }
            else
            {
                RemoveClassUI(classData);
            }
        }

        private void CreateClassInformationUI(D_ClassEffect classData, int count)
        {
            var classInformationUI = PoolManager.Instance.MainPools.GetObject(classDashboardUIPrefab);
            if (classInformationUI != null)
            {
                classInformationUI.transform.SetParent(transform);
                classInformationUI.gameObject.SetActive(true);
                classInformationUI.Initialize(classData, count);
                activeClassUIs[classData] = classInformationUI;
            }
        }

        private void RemoveClassUI(D_ClassEffect classData)
        {
            if (activeClassUIs.TryGetValue(classData, out var classUI))
            {
                activeClassUIs.Remove(classData);

                // Return to pool via IObjectPoolItem interface
                if (classUI.TryGetComponent<IObjectPoolItem>(out var poolItem))
                {
                    poolItem.ReturnItem();
                }
                else
                {
                    // Fallback to direct pool return
                    PoolManager.Instance.MainPools.ReturnObject(classUI);
                }
            }
        }

        private void OnDestroy()
        {
            if (ClassTracker.Instance != null)
            {
                ClassTracker.Instance.OnClassCountChanged -= HandleClassCountChanged;
            }
        }
    }
}
