using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Fighters=Il2CppSystem.Collections.Generic.List<EPLEJJOJJGD>;
namespace Vow.Counters;

internal static partial class CombatTargetRecovery {
    // A positive native support score is required. Existing buffs/recovery with
    // no benefit must not be looped just to make the actor appear active.
    static void UsefulSupport(GPHDJKNBMEJ a,ref CPKABDGLLIM chosen,ref Fighters targets,ref Vector3 point,ref float best){
        foreach(var row in a.COGHPBGPMKP){var c=row.Key;var p=row.Value;
            if(c==null||p?.NEOAJMAAMKN==null||c.DEDODPGACMI==CPKABDGLLIM.MHPALKEHNBD.Attack||
               !float.IsFinite(p.PNBGPNCAODM)||p.PNBGPNCAODM<=0||a.GKIDNFBPHAF?.Contains(c)!=true||
               a.HEIEHODPMOI(c,false)>a.PDEMNBJGOEO||a.PLOFBFGFKAM(c,false)>a.KEMDCFEIMJB)continue;
            foreach(var g in p.NEOAJMAAMKN){
                if(!Finite(g.Key)||g.Value==null||g.Value.Count==0)continue;
                bool alive=true;foreach(var t in g.Value)if(t?.GetAttribute()==null||t.GetAttribute().FPELJCJANGH<=0){alive=false;break;}
                if(!alive||p.PNBGPNCAODM<=best)continue;
                chosen=c;targets=g.Value;point=g.Key;best=p.PNBGPNCAODM;
            }
        }
    }
    // Called only when the selector returned null, only for cards that survived
    // its native hand/cost/status eligibility filtering. Never widen range or
    // move a transform to turn an unreachable attack into a legal one.
    static void RepairAttack(GPHDJKNBMEJ a,ref CPKABDGLLIM chosen,ref Fighters targets,ref Vector3 point,ref float best){
        var actor=a.BIBGGHEHIMK;var f=Fi_Controller.LLKIMGGKPLM;
        if(f==null||actor==null)return;int rebuilt=0;
        foreach(var row in a.COGHPBGPMKP){
            var card=row.Key;var old=row.Value;
            if(card==null||old==null||card.DEDODPGACMI!=CPKABDGLLIM.MHPALKEHNBD.Attack||
               !float.IsFinite(old.PNBGPNCAODM)||old.PNBGPNCAODM<0||a.GKIDNFBPHAF?.Contains(card)!=true||
               a.HEIEHODPMOI(card,false)>a.PDEMNBJGOEO||a.PLOFBFGFKAM(card,false)>a.KEMDCFEIMJB)continue;
            if(old.NEOAJMAAMKN?.Count>0)continue;
            if(++rebuilt>32)break;
            var legal=f.TargetListHelper(actor,a.PIAKIMHEAKB(card,true),card.NHMGAICNLGJ,card.DKLAPACLDAO,true,true);
            if(legal==null||legal.Count==0)continue;
            FLLHKFNPAJL plan=null;
            try{
                plan=FLLHKFNPAJL.ALDDOHJIKJL();
                switch(card.DGJPNIBPDDG){
                    case CPKABDGLLIM.GONADEACKGB.Target:plan.KJKJONHIFHO(legal);break;
                    case CPKABDGLLIM.GONADEACKGB.Circle:plan.OONHANCKBPH(card,legal,legal);break;
                    case CPKABDGLLIM.GONADEACKGB.Fan:plan.GJAAHJODEFC(actor,card,legal,legal);break;
                    case CPKABDGLLIM.GONADEACKGB.Line:
                    case CPKABDGLLIM.GONADEACKGB.TargetLine:plan.BJBFFDOGJEJ(actor,card,legal,legal);break;
                    default:continue;
                }
                if(plan.NEOAJMAAMKN==null)continue;
                foreach(var group in plan.NEOAJMAAMKN){
                    if(!Finite(group.Key)||!Valid(group.Value,a.MDCFKOCMANF))continue;
                    float value=Math.Max(.01f,old.PNBGPNCAODM)*GroupValue(group.Value,actor);
                    if(value<=best)continue;
                    var copy=new Fighters();foreach(var t in group.Value)if(!copy.Contains(t))copy.Add(t);
                    chosen=card;targets=copy;point=group.Key;best=value;
                }
            }finally{plan?.Recycle();}
        }
    }
}
