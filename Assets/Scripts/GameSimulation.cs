using UnityEngine;

// Optional simulation helper to test the system from the Unity Editor.
public class GameSimulation : MonoBehaviour
{
    private PlayerWeaponController playerWeaponController;
    private WeaponHud hud;

    void Start()
    {
        hud = new WeaponHud();

        playerWeaponController = gameObject.AddComponent<PlayerWeaponController>();
    }

    void Update()
    {
        // Quick debug controls:
        // Left mouse = fire
        if (Input.GetMouseButtonDown(0))
        {
            playerWeaponController.FireCurrent();
        }

        // R = reload
        if (Input.GetKeyDown(KeyCode.R))
        {
            playerWeaponController.ReloadCurrent();
        }

        // 1 = equip Primary 1, 2 = equip Primary 2, 3 = equip Secondary
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            playerWeaponController.EquipWeapon(playerWeaponController.PrimaryWeaponSlot1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            playerWeaponController.EquipWeapon(playerWeaponController.PrimaryWeaponSlot2);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            playerWeaponController.EquipWeapon(playerWeaponController.SecondaryWeapon);
        }
    }
}
