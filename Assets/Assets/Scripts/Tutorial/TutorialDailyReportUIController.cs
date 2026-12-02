using Assets.Scripts.Data.Domain;
using Assets.Scripts.Data.Persistence;
using UnityEngine;

public class TutorialDailyreportUIController : DataPersistenceObject
{
    [Header("Tutorial UI")]
    [SerializeField] private GameObject tutorialCanvas;
    [Header("Tutorial Popups")]
    [SerializeField] private GameObject tutorialPopup;

    private bool _hasReadDailyReportTutorial;

    private void Start() => ShowTutorial();

    private void ShowTutorial()
    {
        if (_hasReadDailyReportTutorial) return;

        tutorialPopup.SetActive(true);
        tutorialCanvas.SetActive(true);
    }

    public void CloseTutorial()
    {
        tutorialPopup.SetActive(false);
        tutorialCanvas.SetActive(false);
        _hasReadDailyReportTutorial = true;
    }

    protected override void Load(GameData data) =>
        _hasReadDailyReportTutorial = data.Tutorials.TryGetValue("DailyReport", out bool read) && read;

    protected override void Save(ref GameData data) =>
        data.Tutorials["DailyReport"] = _hasReadDailyReportTutorial;
}
