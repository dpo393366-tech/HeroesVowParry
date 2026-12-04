using System;
using System.Collections.Generic;
using Debaters=Il2CppSystem.Collections.Generic.List<NPCCtrl>;
namespace Vow.Counters;

internal static partial class CombatTargetRecovery {
    // Only a failed native choice can enter this recovery path. The native
    // candidate map still owns card eligibility, including status restrictions.
    static void RepairDebate(HAJCFDPHNMG a,ref ALGDCHJGFKH chosen,ref Debaters targets,ref float best){
        var f=De_Controller.LLKIMGGKPLM;var actor=a.BIBGGHEHIMK;
        if(f==null||actor==null)return;int rebuilt=0;
        foreach(var row in a.COGHPBGPMKP){
            var card=row.Key;var plan=row.Value;
            if(card==null||plan==null||card.DEDODPGACMI!=ALGDCHJGFKH.AHJCNIDMBBP.Attack||
                a.GKIDNFBPHAF?.Contains(card)!=true||a.HEIEHODPMOI(card,false)>a.PDEMNBJGOEO||
                !float.IsFinite(plan.PNBGPNCAODM)||plan.PNBGPNCAODM<0||plan.PJKEIAHJLOB?.Count>0)continue;
            if(++rebuilt>8)break;
            // Identical target helper and grouping call used by the game's
            // HMAJOLPFFMO selector. Never add arbitrary roster members.
            var legal=f.TargetListHelper(actor,card);if(legal==null||legal.Count==0)continue;
            float score=plan.PNBGPNCAODM;
            plan.OGPKOPIIHGC(a.MIMABEJLPAJ(card),legal);
            if(plan.PJKEIAHJLOB==null)continue;
            foreach(var group in plan.PJKEIAHJLOB){
                if(!Valid(group,a.MDCFKOCMANF))continue;
                float value=Math.Max(.01f,score)*GroupValue(group);
                if(value<=best)continue;
                chosen=card;targets=group;best=value;
            }
        }
    }
    static void DebateSupport(HAJCFDPHNMG a,ref ALGDCHJGFKH chosen,ref Debaters targets,ref float best){
        foreach(var row in a.COGHPBGPMKP){
            var card=row.Key;var plan=row.Value;
            if(card==null||plan?.PJKEIAHJLOB==null||card.DEDODPGACMI==ALGDCHJGFKH.AHJCNIDMBBP.Attack||
                !float.IsFinite(plan.PNBGPNCAODM)||plan.PNBGPNCAODM<=best||
                a.GKIDNFBPHAF?.Contains(card)!=true||a.HEIEHODPMOI(card,false)>a.PDEMNBJGOEO)continue;
            foreach(var group in plan.PJKEIAHJLOB){
                if(group==null||group.Count==0)continue;
                bool alive=true;foreach(var t in group)if(t==null||t.m_debateAttribute==null||t.m_debateAttribute.FPELJCJANGH<=0){alive=false;break;}
                if(!alive)continue;
                chosen=card;targets=group;best=plan.PNBGPNCAODM;break;
            }
        }
    }
}
