
using System.Collections;
using UnityEngine;

public class LogoScreenManager : GameScreenManager
{
   private Coroutine LogoSplashCO;
   protected override void InitManager()
   {
      base.InitManager();
      WaitForLogoSplashScreen();
   }
   
/// <summary>
/// Wait until game manager and event manager are initialized
/// </summary>

   private void WaitForLogoSplashScreen()
   {
      
      LogoSplashCO = StartCoroutine(WaitForLogoSplashScreenCoroutine());
   }

   private IEnumerator WaitForLogoSplashScreenCoroutine()
   {
      yield return new WaitForSeconds(3f);
      yield return new WaitUntil(() => gameManager.IsInit);
      //Load Game Screen
      gameManager.LoadGameScreen(GameManager.GameStates.GameScreen);
   }
}
