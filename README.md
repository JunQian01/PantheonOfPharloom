# Pantheon of Pharloom

A mod that lets you re-fight bosses and take on boss rush challenges similar to Godhome.  
It also includes useful features such as the ability to switch your nail upgrade and certain abilities directly from the mod’s UI menu.

Note: Some abilities and upgrades, such as health and silk, can’t be modified yet as this mod is still a WIP.

---

## Installation

1. Install [BepInEx](https://docs.bepinex.dev/articles/user_guide/installation/index.html#installing-bepinex-1).
2. Download **Pantheon of Pharloom** from **Thunderstore**.  
3. Unzip the downloaded file.  
4. Place the included `.dll` file into `BepInEx/plugins` folder.
    - **NOTE**: you will have to lauch the game once after installing BepInEx for the plugins folder to show up.
    - On Linux, you have to do some additional setup as shown [here for Bepinix](https://docs.bepinex.dev/articles/user_guide/installation/index.html?tabs=tabid-nix#tabpanel_bHGHmlrG6S-2_tabid-nix).

## How to Use

- After loading a save file, press **B** to toggle the Boss Rush Menu on or off.  
- From the menu, you can:
  - Select and re-fight individual bosses  
  - Start a boss rush sequence  
  - Adjust your nail upgrades and abilities  

---

## Important Notes

- I patch the save game routine to do nothing while the mod is active to prevent players from accidently messing up the save file (because the boss fights set a lot of flags/triggers). Therefore, you won't be do normal progression while mod is active for now.
    - **NOTE:** I'd still highly recommend making  a backup of your save file, just in case.
- For the best experience, use a **100% save file** (or one where you’ve already fought all bosses). 
  - You can’t currently re-fight bosses you haven’t defeated yet, but the boss rush should still be functional regardless if you've fought the boss already or not.

---

## Screenshots and Videos

[Quick Demo](https://youtu.be/ABDr8a4e1rc)

## Status

Planned additions:
- Adjustable health/silk, toggle double jump
- Additional UI polish and improvements  
- Boss rush Stats
- Better spawn points for bosses
- Remove annoying gauntlets

Known Issues:

- Janky transition after defeating Act 2 Final Boss.

---

## Feedback

If you encounter issues or bugs or have suggestions, please let me know.
