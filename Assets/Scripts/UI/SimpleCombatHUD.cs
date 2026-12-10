using UnityEngine;

public class SimpleCombatHUD : MonoBehaviour
{
    public Health playerHealth;
    public BasicRifle rifle;
    public PlayerInventory inventory;
    public WeaponLoadout loadout;

    private GUIStyle labelStyle;

    void OnGUI()
    {
        if (labelStyle == null)
        {
            labelStyle = new GUIStyle(GUI.skin.label);
            labelStyle.fontSize = 18;
            labelStyle.fontStyle = FontStyle.Bold;
            labelStyle.normal.textColor = Color.white;
        }

        float centerX = Screen.width * 0.5f;
        float centerY = Screen.height * 0.5f;

        // Minimal center crosshair.
        GUI.color = Color.white;
        GUI.DrawTexture(new Rect(centerX - 1f, centerY - 9f, 2f, 7f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(centerX - 1f, centerY + 2f, 2f, 7f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(centerX - 9f, centerY - 1f, 7f, 2f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(centerX + 2f, centerY - 1f, 7f, 2f), Texture2D.whiteTexture);

        if (playerHealth != null)
            GUI.Label(new Rect(20f, Screen.height - 42f, 220f, 28f),
                "HP: " + Mathf.CeilToInt(playerHealth.CurrentHealth) + " / " +
                Mathf.CeilToInt(playerHealth.maxHealth), labelStyle);

        BasicRifle displayedWeapon = loadout != null && loadout.ActiveWeapon != null ? loadout.ActiveWeapon : rifle;
        if (displayedWeapon != null)
            GUI.Label(new Rect(Screen.width - 170f, Screen.height - 42f, 150f, 28f),
                "AMMO: " + displayedWeapon.AmmoInMagazine + " / " + displayedWeapon.ReserveAmmo + "  [" + displayedWeapon.weaponName + "]", labelStyle);

        if (loadout != null)
            GUI.Label(new Rect(Screen.width - 210f, 20f, 200f, 28f), "WEAPONS: 1 / 2 / 3", labelStyle);

        if (inventory != null)
            GUI.Label(new Rect(20f, Screen.height - 70f, 220f, 28f),
                "MEDKITS: " + inventory.Medkits + " (H to use)", labelStyle);

        if (Input.GetMouseButton(1))
            GUI.Label(new Rect(centerX + 18f, centerY + 12f, 100f, 24f), "AIM", labelStyle);
    }
}
