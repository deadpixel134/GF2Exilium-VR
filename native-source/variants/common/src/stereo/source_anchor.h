#ifndef GF2_SOURCE_ANCHOR_H
#define GF2_SOURCE_ANCHOR_H
#include "pose_composition.h"
/* Presentation state only: no XR/head reference is stored or modified. */
typedef struct {PoseSourceAnchor anchor;unsigned long long last_generation;} SourceAnchorState;
static void source_anchor_retire(SourceAnchorState *state) {
    if(state) state->anchor=(PoseSourceAnchor){0};
}
/* Keep the same level basis on capture, live follow, and camera return.
   Inheriting the game camera's pitch tilts the yaw axis relative to the HMD.
   Build the entire anchor before committing so invalid input leaves it intact. */
static int source_anchor_level(PoseSourceAnchor *out,const PoseMath *math,
                               unsigned long long generation,const ManagedEyePose *source,
                               float units_per_meter) {
    double q[4],angles[3];
    if(!pose_read(math,source,q) || !pose_angles(math,q,angles)) return 0;
    PoseSourceAnchor next={.source_generation=generation,.units_per_meter=units_per_meter};
    if(!eye_optics_float(angles[0],&next.yaw)) return 0;
    for(unsigned i=0;i<3;++i) next.position[i]=source->position[i];
    *out=next;return 1;
}
static int source_anchor_capture(SourceAnchorState *state,const PoseMath *math,
                                  unsigned long long generation,const ManagedEyePose *source,
                                  float units_per_meter) {
    if(!state || !math || !math->sqrt || !math->atan2 || !source || !generation ||
       state->anchor.source_generation || generation<=state->last_generation) return 0;
    float checked;
    if(!eye_optics_float(units_per_meter,&checked) || !(units_per_meter>0)) return 0;
    if(!source_anchor_level(&state->anchor,math,generation,source,units_per_meter)) return 0;
    state->last_generation=generation;return 1;
}
static int source_anchor_current(const SourceAnchorState *state,unsigned long long generation,float units_per_meter) {
    return state && generation && state->anchor.source_generation==generation &&
        state->anchor.units_per_meter==units_per_meter;
}
/* Live presentation update for an already validated source generation. All
   validation precedes commit. No XR reference, accumulation or source mutation. */
static inline int source_anchor_follow(SourceAnchorState *state,const PoseMath *math,
                                        unsigned long long generation,const ManagedEyePose *source,
                                        float units_per_meter) {
    if(!source_anchor_current(state,generation,units_per_meter) || !math ||
       !math->sqrt || !math->atan2 || !source) return 0;
    return source_anchor_level(&state->anchor,math,generation,source,units_per_meter);
}
#endif
