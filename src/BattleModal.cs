using UnityEngine;
namespace Vow.Counters;
internal static class BattleModal {
#if DuelCounters
    internal static bool Visible=>
        (UI_MenuUI.HBPDANLMOMG&&UI_MenuUI.HBPDANLMOMG.gameObject.activeInHierarchy)||
        (UI_SettingUI.HBPDANLMOMG&&UI_SettingUI.HBPDANLMOMG.gameObject.activeInHierarchy);
#else
    internal static bool Visible=>false;
#endif
}
