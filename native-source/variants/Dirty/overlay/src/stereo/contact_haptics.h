#ifndef GF2VR_CONTACT_HAPTICS_H
#define GF2VR_CONTACT_HAPTICS_H
#include "contact_haptic_config.h"
/* Dirty-only output. Unity main publishes POD; the existing XR worker owns
   actions, binding, feedback and teardown. Neither side waits on the other. */
typedef struct {
    unsigned lock, mask, route;
    unsigned long long epoch, generation, tick[2];
} ContactHapticMailbox;
static ContactHapticMailbox contact_haptic_mailbox;
/* XR writes this focus/session lease; main may only echo an unchanged lease.
   Changing eligibility invalidates events on both sides, including events
   still waiting in managed code when the XR consumer loses focus. */
static unsigned contact_haptic_route;
static void contact_haptic_eligibility(int active) {
    unsigned old=__atomic_load_n(&contact_haptic_route,__ATOMIC_RELAXED);
    if((old&1u)!=(unsigned)(active!=0))
        __atomic_store_n(&contact_haptic_route,((old+2u)&~1u)|(unsigned)(active!=0),__ATOMIC_RELEASE);
}
static int contact_haptic_lock(ContactHapticMailbox *m) {
    unsigned expected=0;
    return __atomic_compare_exchange_n(&m->lock,&expected,1,0,__ATOMIC_ACQUIRE,__ATOMIC_RELAXED);
}
/* Bounded telemetry only: never gates, delays or retries feedback. Each
   owner thread passes its own counter. */
static void contact_haptic_event(const char *name,unsigned *budget,unsigned long long value) {
    if(*budget>=512 || !GF2VR_LOGGING_ALLOWED())return;
    ++*budget;event(name,value,GetCurrentThreadId());
}
static void contact_haptic_publish(unsigned mask,unsigned long long epoch,
    unsigned long long generation,unsigned long long tick,unsigned route) {
    ContactHapticMailbox *m=&contact_haptic_mailbox;
    if(!contact_haptic_lock(m))return;
    /* Coalesce only simultaneous unconsumed edges of this exact owner. */
    if(mask && (!(route&1u) || route!=__atomic_load_n(&contact_haptic_route,__ATOMIC_ACQUIRE))) {
        __atomic_store_n(&m->lock,0,__ATOMIC_RELEASE);return;
    }
    if(m->epoch!=epoch || m->generation!=generation || m->route!=route || !mask)m->mask=0;
    m->route=route;
    m->epoch=epoch;m->generation=generation;
    for(unsigned h=0;h<2;++h)if(mask&(1u<<h))m->tick[h]=tick;
    m->mask|=mask&3;
    __atomic_store_n(&m->lock,0,__ATOMIC_RELEASE);
}
typedef struct {
    XrAction action;XrPath hands[2];XrSession session;
    PFN_xrApplyHapticFeedback apply;PFN_xrStopHapticFeedback stop;
    unsigned active,profiles;
    ContactHapticSettings settings;
} ContactHapticActions;
static void contact_haptic_cancel(ContactHapticActions *a) {
    contact_haptic_eligibility(0);
    if(a->action && a->stop)for(unsigned h=0;h<2;++h)if(a->active&(1u<<h)) {
        XrHapticActionInfo info={0};info.type=XR_TYPE_HAPTIC_ACTION_INFO;
        info.action=a->action;info.subactionPath=a->hands[h];
        (void)a->stop(a->session,&info);
    }
    a->active=0;
    /* XR consumes/discards only; do not reset the live mailbox or its lock. */
    ContactHapticMailbox *m=&contact_haptic_mailbox;
    if(contact_haptic_lock(m)){m->mask=0;__atomic_store_n(&m->lock,0,__ATOMIC_RELEASE);}
}
static void contact_haptic_open(ContactHapticActions *a,PFN_xrGetInstanceProcAddr get,
    PFN_xrCreateAction create,PFN_xrStringToPath path,XrInstance instance,XrSession session,XrActionSet set) {
    a->session=session;a->settings=contact_haptic_defaults();
    if(get(instance,"xrApplyHapticFeedback",(PFN_xrVoidFunction *)&a->apply)!=XR_SUCCESS || !a->apply ||
       get(instance,"xrStopHapticFeedback",(PFN_xrVoidFunction *)&a->stop)!=XR_SUCCESS || !a->stop)return;
    if(path(instance,"/user/hand/left",&a->hands[0])!=XR_SUCCESS ||
       path(instance,"/user/hand/right",&a->hands[1])!=XR_SUCCESS)return;
    XrActionCreateInfo info={0};info.type=XR_TYPE_ACTION_CREATE_INFO;
    info.actionType=XR_ACTION_TYPE_VIBRATION_OUTPUT;info.countSubactionPaths=2;info.subactionPaths=a->hands;
    const char *name="character_contact",*label="Character contact";
    for(unsigned n=0;name[n];++n)info.actionName[n]=name[n];
    for(unsigned n=0;label[n];++n)info.localizedActionName[n]=label[n];
    if(create(set,&info,&a->action)!=XR_SUCCESS)a->action=0;
}
static XrResult contact_haptic_suggest(ContactHapticActions *a,PFN_xrSuggestInteractionProfileBindings suggest,
    PFN_xrStringToPath path,XrInstance instance,unsigned profile,const XrInteractionProfileSuggestedBinding *base) {
#ifdef GF2VR_LIVE_SETTINGS
    if(a->action && base->countSuggestedBindings<=48) {
#else
    if(a->action && base->countSuggestedBindings<=24) {
#endif
        XrPath left=0,right=0;
        if(path(instance,"/user/hand/left/output/haptic",&left)==XR_SUCCESS &&
           path(instance,"/user/hand/right/output/haptic",&right)==XR_SUCCESS) {
#ifdef GF2VR_LIVE_SETTINGS
            XrActionSuggestedBinding bindings[50];
#else
            XrActionSuggestedBinding bindings[26];
#endif
            for(unsigned n=0;n<base->countSuggestedBindings;++n)bindings[n]=base->suggestedBindings[n];
            bindings[base->countSuggestedBindings]=(XrActionSuggestedBinding){a->action,left};
            bindings[base->countSuggestedBindings+1]=(XrActionSuggestedBinding){a->action,right};
            XrInteractionProfileSuggestedBinding combined=*base;
            combined.countSuggestedBindings+=2;combined.suggestedBindings=bindings;
            XrResult result=suggest(instance,&combined);
            if(result==XR_SUCCESS){a->profiles|=1u<<profile;return result;}
        }
    }
    /* Optional haptic failure must preserve the original input suggestions. */
    a->profiles&=~(1u<<profile);
    return suggest(instance,base);
}
static unsigned contact_haptic_take(unsigned long long epoch,unsigned long long generation,unsigned long long now) {
    ContactHapticMailbox *m=&contact_haptic_mailbox;
    if(!contact_haptic_lock(m))return 0;
    unsigned mask=m->mask;m->mask=0;unsigned queued=mask;
    unsigned route=__atomic_load_n(&contact_haptic_route,__ATOMIC_ACQUIRE);
    if(!(route&1u) || route!=m->route || !epoch || !generation || epoch!=m->epoch || generation!=m->generation)mask=0;
    for(unsigned h=0;h<2;++h)if(now<m->tick[h] || now-m->tick[h]>100)mask&=~(1u<<h);
    __atomic_store_n(&m->lock,0,__ATOMIC_RELEASE);
    /* XR owner: low byte queued hands, next byte hands that survived. */
    static unsigned taken;
    if(queued)contact_haptic_event("contact_haptic_taken",&taken,(unsigned long long)queued|((unsigned long long)mask<<8));
    return mask;
}
static void contact_haptic_frame(ContactHapticActions *a,unsigned long long epoch,unsigned long long generation,
    unsigned long long now,int eligible,unsigned tracked) {
    /* Bits: 0 eligible, 1 action, 2 amplitude, 3 duration; 8-15 profiles;
       16-23 strength percent; 32-63 duration in milliseconds. */
    static unsigned gates,applies;static unsigned long long prior_gate=~0ull;
    unsigned long long gate=(eligible?1ull:0)|(a->action?2ull:0)|(a->settings.amplitude>0?4ull:0)|
        (a->settings.duration>0?8ull:0)|((unsigned long long)(a->profiles&255u)<<8)|
        ((unsigned long long)(unsigned)(a->settings.amplitude*100.f+.5f)<<16)|
        ((unsigned long long)(unsigned)(a->settings.duration/1000000)<<32);
    if(gate!=prior_gate){prior_gate=gate;contact_haptic_event("contact_haptic_gate",&gates,gate);}
    if(!eligible || !a->action || !a->profiles || a->settings.amplitude<=0 || a->settings.duration<=0){contact_haptic_cancel(a);return;}
    contact_haptic_eligibility(1);
    unsigned mask=contact_haptic_take(epoch,generation,now);
    for(unsigned h=0;h<2;++h) {
        XrHapticActionInfo info={0};info.type=XR_TYPE_HAPTIC_ACTION_INFO;
        info.action=a->action;info.subactionPath=a->hands[h];
        if(!(tracked&(1u<<h))) {
            if(a->active&(1u<<h))(void)a->stop(a->session,&info);
            a->active&=~(1u<<h);continue;
        }
        if(!(mask&(1u<<h)))continue;
        XrHapticVibration pulse={0};pulse.type=XR_TYPE_HAPTIC_VIBRATION;
        pulse.duration=a->settings.duration;
        pulse.frequency=XR_FREQUENCY_UNSPECIFIED;pulse.amplitude=a->settings.amplitude;
        XrResult applied=a->apply(a->session,&info,(const XrHapticBaseHeader *)&pulse);
        if(applied==XR_SUCCESS)a->active|=1u<<h;
        /* Low byte hand; high 32 bits OpenXR result. */
        contact_haptic_event("contact_haptic_apply",&applies,h|((unsigned long long)(unsigned)applied<<32));
    }
}
#endif
