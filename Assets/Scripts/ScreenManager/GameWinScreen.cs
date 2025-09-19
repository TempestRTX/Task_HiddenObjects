using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class GameWinScreen : GameScreenManager
{
    [SerializeField] private GameObject targetPrefab;
    [SerializeField] private GameObject completedparent;
    [SerializeField] private GameObject todoParent;
    
    [SerializeField] private GameObject completed;
    [SerializeField] private GameObject notCompleted;
    
    protected override void InitManager()
    {
        base.InitManager();
        CheckTargets();
    }
    
    

    private void CheckTargets()
    {
        var Dto = gameManager.GetGameData();
        bool iscomplete=!(Dto.Where(x=>x.wascollected==false).Count()>0);
        if (iscomplete)
        {
            //show the congrats banner
            completed.SetActive(true);
        }
        else
        {
            //show the items
            notCompleted.SetActive(true);

            var completed = gameManager.GetGameData().Where(x => x.wascollected == true);
            foreach (var sprite in completed)
            {
                GameObject item = Instantiate(targetPrefab, completedparent.transform);
                item.GetComponent<Image>().sprite = sprite.icon;
            }
            
            var notcompleted= gameManager.GetGameData().Where(x => x.wascollected == false);
            foreach (var sprite in notcompleted)
            {
                GameObject item = Instantiate(targetPrefab, todoParent.transform);
                item.GetComponent<Image>().sprite = sprite.icon;
            }

            
        }
        
    }

    public void restartGame()
    {
        gameManager.LoadGameScreen(GameManager.GameStates.GameScreen);
    }

    
}
