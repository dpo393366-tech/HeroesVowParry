using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace Vow.Counters;

// Remove native buff instances at a LateUpdate boundary, never while the
// native hit/buff dispatcher may be enumerating their lists.
internal static class GroggyBuffs
{
    static readonly List<GOFBFEJNJEH> fight=new();
    static readonly List<JFCFLLHGFHP> debate=new();
    static readonly HashSet<IntPtr> seen=new();
    static bool clearing;
    static double nextError;
    internal static void Install(Harmony h){
        h.Patch(AccessTools.DeclaredMethod(typeof(GPHDJKNBMEJ),"BKHCODLOGPI"),postfix:new HarmonyMethod(typeof(GroggyBuffs),nameof(Invincible)){priority=Priority.Last});
        h.Patch(AccessTools.DeclaredMethod(typeof(GPHDJKNBMEJ),"LNKMBFHJMFA"),prefix:new HarmonyMethod(typeof(GroggyBuffs),nameof(ApplyFight)){priority=Priority.First});
        h.Patch(AccessTools.DeclaredMethod(typeof(HAJCFDPHNMG),"LNKMBFHJMFA"),prefix:new HarmonyMethod(typeof(GroggyBuffs),nameof(ApplyDebate)){priority=Priority.First});
    }
    // This check is immediate, including the interval before deferred cleanup.
    internal static void Invincible(GPHDJKNBMEJ __instance,ref bool __result){if(EnemyGroggy.IsStunned(false,__instance.Pointer))__result=false;}
    internal static bool ApplyFight(GPHDJKNBMEJ __instance,LCNIIMFNGHF __0)=>__0==null||!__0.MNOBBFOCEGK||!EnemyGroggy.IsStunned(false,__instance.Pointer);
    internal static bool ApplyDebate(HAJCFDPHNMG __instance,AGEFJLOIACE __0)=>__0==null||!__0.MNOBBFOCEGK||!EnemyGroggy.IsStunned(true,__instance.Pointer);
    static void Error(Exception ex){if(Time.unscaledTimeAsDouble<nextError)return;nextError=Time.unscaledTimeAsDouble+5;DuelCounters.Warn("그로기 버프 해제: "+ex.Message);}
    static void Collect(Il2CppSystem.Collections.Generic.List<GOFBFEJNJEH> list){
        if(list==null)return;
        for(int i=0;i<list.Count;i++){var b=list[i];if(b!=null&&b.PAEABACMIMN?.MNOBBFOCEGK==true&&seen.Add(b.Pointer))fight.Add(b);}
    }
    static void Collect(Il2CppSystem.Collections.Generic.List<JFCFLLHGFHP> list){
        if(list==null)return;
        for(int i=0;i<list.Count;i++){var b=list[i];if(b!=null&&b.PAEABACMIMN?.MNOBBFOCEGK==true&&seen.Add(b.Pointer))debate.Add(b);}
    }
    internal static void Purge(GPHDJKNBMEJ attr){
        if(clearing||attr==null||!EnemyGroggy.IsStunned(false,attr.Pointer))return;
        // Native full removal accesses all three collections. Do not call it
        // against a partly constructed or already disposed combat attribute.
        if(attr.HAFLPIPDKPM==null||attr.JPGFLBJDAFE==null||attr.FGHBFAODBPG==null)return;
        clearing=true;int removed=0;
        try{
            Collect(attr.HAFLPIPDKPM);Collect(attr.JPGFLBJDAFE);Collect(attr.FGHBFAODBPG);
            foreach(var b in fight)try{
                if(b.BIBGGHEHIMK?.GetAttribute()?.Pointer!=attr.Pointer||b.PAEABACMIMN?.MNOBBFOCEGK!=true)continue;
                if(!attr.HAFLPIPDKPM.Contains(b)&&!attr.JPGFLBJDAFE.Contains(b)&&!attr.FGHBFAODBPG.Contains(b))continue;
                // BOBGMAACOKO removes from all collections, recycles the visual,
                // and refreshes icons. Unlike ordinary dispel, it does not honor
                // the definition's unDelete flag. Never edit that shared flag.
                b.BOBGMAACOKO();removed++;
            }catch(Exception ex){Error(ex);}
            if(removed>0)DuelCounters.StabilityNote($"groggy dispel fight={attr.Pointer} removed={removed}");
        }catch(Exception ex){Error(ex);}
        finally{fight.Clear();seen.Clear();clearing=false;}
    }
    internal static void Purge(HAJCFDPHNMG attr){
        if(clearing||attr==null||!EnemyGroggy.IsStunned(true,attr.Pointer))return;
        if(attr.HAFLPIPDKPM==null||attr.JPGFLBJDAFE==null||attr.FGHBFAODBPG==null)return;
        clearing=true;int removed=0;
        try{
            Collect(attr.HAFLPIPDKPM);Collect(attr.JPGFLBJDAFE);Collect(attr.FGHBFAODBPG);
            foreach(var b in debate)try{
                if(b.BIBGGHEHIMK?.m_debateAttribute?.Pointer!=attr.Pointer||b.PAEABACMIMN?.MNOBBFOCEGK!=true)continue;
                if(!attr.HAFLPIPDKPM.Contains(b)&&!attr.JPGFLBJDAFE.Contains(b)&&!attr.FGHBFAODBPG.Contains(b))continue;
                b.CMDHNMACAOE();removed++;
            }catch(Exception ex){Error(ex);}
            if(removed>0)DuelCounters.StabilityNote($"groggy dispel debate={attr.Pointer} removed={removed}");
        }catch(Exception ex){Error(ex);}
        finally{debate.Clear();seen.Clear();clearing=false;}
    }
}
