using System;
using System.Threading.Tasks;
using DG.Tweening;
using GreenTomato.Data;
using Src.MainScene.CurrentSelectedCardsManagers;
using Src.MainScene.CurrentSelectedCardsManagers.Dto;
using Src.Persistant.Data;
using UnityEngine;
using Zenject;

namespace Src.MainScene.UI
{
    public class RemovePanelUI:MonoBehaviour
    {
      
    [SerializeField] CanvasGroup _canvasGroup;
    [SerializeField] private GameObject _challengeText;
    [SerializeField] private GameObject _packageText;
    [Inject] private IPackageRepository _packageRepository;
    [Inject] private IChallengeRepository _challengeRepository;
    [Inject] private ICurrentSelectedCardsManager _currentSelectedCardsManager;
    private string _id;
    private bool _isPackage;
    public Action<(bool isPackge,string id)> OnRemove;
    public void OnRemoveClick()
    {
        if (_isPackage)
        {
            _packageRepository.DeletePackage(_id);
            _currentSelectedCardsManager.RemovePackage(_id);
        }
        else
        {
            _currentSelectedCardsManager.RemoveChallenge(_id);
            _challengeRepository.DeleteChallenge(_id);
        }
        OnRemove?.Invoke((_isPackage,_id));
        Close();
    }

    public async void Close()
    {
        await Fade(false);
        gameObject.SetActive(false);
    }

    public async void Open(bool isPackage,string id)
    {
        _isPackage = isPackage;
        _id = id;
        _challengeText.SetActive(!isPackage);
        _packageText.SetActive(isPackage);
        gameObject.SetActive(true);
        await Fade(true);
    }

    private async Task Fade(bool fadeIn)
    {
        var initAlpha = fadeIn ? 0.0f : 1.0f;
        var destAlpha = fadeIn ? 1.0f : 0.0f;
        _canvasGroup.alpha = initAlpha;
        _canvasGroup.DOFade(destAlpha, .3f).SetEase(Ease.InOutBounce);
        await Task.Delay(200);
        _canvasGroup.alpha = destAlpha;
    }
    }
}