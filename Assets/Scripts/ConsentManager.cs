using System.Collections.Generic;
using GoogleMobileAds.Ump.Api;
using UnityEngine;

/// <summary>
/// Проверка согласия пользователя через Google UMP SDK (Часть A).
/// Запускается первым при старте игры и инициализирует AdsManager только если CanRequestAds() == true.
/// </summary>
public class ConsentManager : MonoBehaviour
{
    [SerializeField] private AdsManager adsManager;

    [Header("Тестирование UMP из Казахстана (Алматы)")]
    [Tooltip("Включите, чтобы сымитировать пользователя из Европы (EEA) и увидеть окно согласия")]
    [SerializeField] private bool debugSimulateEEA = false;

    [Tooltip("Test Device Hashed ID из Logcat (нужен для debugSimulateEEA на реальном телефоне)")]
    [SerializeField] private string testDeviceHashedId = "";

    public bool IsPrivacyOptionsRequired =>
        ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;

    private void Start()
    {
        if (adsManager == null)
        {
            adsManager = AdsManager.Instance;
        }

        var request = new ConsentRequestParameters();

        if (debugSimulateEEA)
        {
            var debugSettings = new ConsentDebugSettings
            {
                DebugGeography = DebugGeography.EEA,
                TestDeviceHashedIds = string.IsNullOrEmpty(testDeviceHashedId)
                    ? new List<string>()
                    : new List<string> { testDeviceHashedId }
            };
            request.ConsentDebugSettings = debugSettings;
        }

        ConsentInformation.Update(request, OnConsentInfoUpdated);
    }

    private void OnConsentInfoUpdated(FormError updateError)
    {
        if (updateError != null)
        {
            Debug.LogWarning("[ConsentManager] Consent update error: " + updateError.Message);
            // При ошибке обновления UMP рекламу в этом запуске не запрашиваем (или проверяем CanRequestAds)
            TryStartAds();
            return;
        }

        ConsentForm.LoadAndShowConsentFormIfRequired((FormError formError) =>
        {
            if (formError != null)
            {
                Debug.LogWarning("[ConsentManager] Consent form error: " + formError.Message);
            }

            TryStartAds();
        });
    }

    private void TryStartAds()
    {
        if (ConsentInformation.CanRequestAds() && adsManager != null)
        {
            adsManager.Init();
        }
    }

    /// <summary>
    /// Привяжите этот метод к кнопке "Privacy Options" в меню Настроек.
    /// </summary>
    public void ShowPrivacyOptionsForm()
    {
        ConsentForm.ShowPrivacyOptionsForm((FormError formError) =>
        {
            if (formError != null)
            {
                Debug.LogWarning("[ConsentManager] Privacy options form error: " + formError.Message);
            }
        });
    }
}
