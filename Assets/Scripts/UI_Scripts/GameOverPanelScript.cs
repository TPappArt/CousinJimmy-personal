using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverPanelScript : MonoBehaviour
{
    [SerializeField] private Button restartButton;

    private void Awake()
    {
        restartButton.onClick.AddListener(() => {

            bool isNews = Blueprints.FoundNow > 0 || Blueprints.FinishedNow.Count > 0;

            if (!isNews || !BlueprintPage.Show(Blueprints.WorkedOn, GameManager.Instance.RestartScene))
                GameManager.Instance.RestartScene();

        });
    }
}
