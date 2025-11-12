using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField]
    private GameObject[] UIPanels; // tous les panneaux (menu, mort, victoire, etc.)

    [Header("Camera Settings")]
    [SerializeField]
    private ThirdPersonOrbitCamBasic playerCameraScript;

    private float defaultHorizontalAimingSpeed;
    private float defaultVerticalAimingSpeed;

    [HideInInspector]
    public bool atLeastOnePanelOpened;

    private void Start()
    {
        defaultHorizontalAimingSpeed = playerCameraScript.horizontalAimingSpeed;
        defaultVerticalAimingSpeed = playerCameraScript.verticalAimingSpeed;
    }

    private void Update()
    {
        // Vérifie si au moins un panel est actif
        atLeastOnePanelOpened = UIPanels.Any(panel => panel.activeSelf);

        if (atLeastOnePanelOpened)
        {
            playerCameraScript.horizontalAimingSpeed = 0;
            playerCameraScript.verticalAimingSpeed = 0;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            playerCameraScript.horizontalAimingSpeed = defaultHorizontalAimingSpeed;
            playerCameraScript.verticalAimingSpeed = defaultVerticalAimingSpeed;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    // ===============================
    // 🩸 ÉCRAN DE MORT
    // ===============================
    public void ShowDeathScreen()
    {
        CloseAllPanels();

        // Cherche le panneau de mort
        var deathPanel = UIPanels.FirstOrDefault(p => p.name.ToLower().Contains("death"));
        if (deathPanel != null)
        {
            var controller = deathPanel.GetComponent<DeathScreenController>();
            if (controller != null)
                controller.Show();
            else
                deathPanel.SetActive(true);
        }

        Time.timeScale = 0f; // met le jeu en pause
    }


    // ===============================
    // 🏆 ÉCRAN DE VICTOIRE
    // ===============================
    /*public void ShowVictoryScreen()
    {
        CloseAllPanels();
        GameObject victoryPanel = UIPanels.FirstOrDefault(p => p.name.ToLower().Contains("victory"));
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }*/

    // ===============================
    // 🔁 REJOUER / CHARGER SCÈNE
    // ===============================
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadNextLevel(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    // ===============================
    // 🔒 Utilitaire interne
    // ===============================
    private void CloseAllPanels()
    {
        foreach (var panel in UIPanels)
        {
            panel.SetActive(false);
        }
    }
}
