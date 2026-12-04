using System;
using System.Collections.Generic;

namespace Vow.Counters;

internal static class ParryRecovery
{
    // Native AP is Int32. Credits survive turns, not battle exit or actor reuse.
    static readonly HashSet<(bool debate,IntPtr attr)> halves=new();
    internal static void Reset()=>halves.Clear();
    internal static void Forget(bool debate,IntPtr attr)=>halves.Remove((debate,attr));
    internal static int HalfPoint(bool debate,IntPtr attr,int current,int cap){
        var key=(debate,attr);
        if(attr==IntPtr.Zero||current<0||cap<=0||current>=cap){halves.Remove(key);return 0;}
        if(halves.Remove(key))return 1;
        halves.Add(key);return 0;
    }
    internal static void FightAP(EPLEJJOJJGD defender){
        var a=defender?.GetAttribute();if(a==null)return;
        if(a.FPELJCJANGH<=0){Forget(false,a.Pointer);return;}
        if(HalfPoint(false,a.Pointer,a.PDEMNBJGOEO,a.LLKJCIHEINC(false))>0)a.HJLKMANGOIH(1,true);
    }
    internal static void DebateAP(NPCCtrl defender){
        var a=defender?.m_debateAttribute;if(a==null)return;
        if(a.FPELJCJANGH<=0){Forget(true,a.Pointer);return;}
        if(HalfPoint(true,a.Pointer,a.PDEMNBJGOEO,a.LLKJCIHEINC(false))>0)a.HJLKMANGOIH(1,true);
    }
}
