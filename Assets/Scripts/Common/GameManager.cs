using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// The Game Manager is responsible for the app level logic
/// =>Scene transitions
/// =>Restarts
/// =>Scoring
/// =>User login
/// </summary>
public class GameManager : GenericSingleton<GameManager>
{
    public enum GameStates
    {
        LogoSplashScreen,
        GameScreen,
        GameOver,
        GameWin
    }

    [Serializable]
    public class GameDTO
    {
        public Sprite icon;
        public bool wascollected=false;
    }
    
    public bool IsInit = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IsInit = true;
    }

    #region Scene Changes

    public void LoadGameScreen(GameStates gameState)
    {
        SceneManager.LoadScene(gameState.ToString());
    }

    #endregion
    

    public void QuitGame()
    {
        Application.Quit();
    }

    #region  Game Data

    private List<GameDTO> gamedata = new List<GameDTO>();

    public void UpdateGameDTO(List<Sprite> SelectedIcons)
    {
        gamedata.Clear();
        foreach (Sprite icon in SelectedIcons)
        {
            GameDTO dto = new GameDTO();
            dto.icon = icon;
            gamedata.Add(dto);
        }
        
    }

    public List<GameDTO> GetGameData()
    {
        return gamedata;
    }

    public void UpdateDTOstatus(Sprite SelectedIcon)
    {
        var dto = gamedata.Where(x=>x.icon == SelectedIcon).FirstOrDefault();
        if (dto != null)
        {
            dto.wascollected = true;
        }
    }

    #endregion
    
}
