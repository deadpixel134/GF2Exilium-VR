// From native-source/variants: zig cc -Icommon/third_party/openxr/include tests/level_camera.c -o level_camera.exe
#include <assert.h>
#include <math.h>
#include <stdio.h>
#include "../common/src/stereo/source_anchor.h"
#include "../common/src/stereo/camera_follow_source.h"
#include "../common/src/stereo/camera_return_policy.h"

static const PoseMath math_api = {sin, cos, sqrt, atan2};
static const double rad = 0.017453292519943295;

static ManagedEyePose pose(double yaw, double pitch, double roll) {
    double y[4]={0,sin(yaw/2),0,cos(yaw/2)}, p[4]={sin(pitch/2),0,0,cos(pitch/2)};
    double r[4]={0,0,sin(roll/2),cos(roll/2)}, q[4];
    pose_multiply(y,p,q);
    pose_multiply(q,r,q);
    ManagedEyePose result={0};
    for(int i=0;i<4;++i) result.rotation[i]=(float)q[i];
    return result;
}
static void near_value(double actual,double expected) {
    assert(fabs(actual-expected)<0.000002);
}
static void check_head(const PoseSourceAnchor *a,double yaw,double pitch,double roll) {
    UnityTrackingInput input={.reference_epoch=1,.frame_id=1,.display_time=1};
    input.reference_head=pose(0,0,0);
    input.head=input.eyes[0]=input.eyes[1]=pose(yaw,pitch,roll);
    ManagedEyePose eyes[2];
    assert(pose_compose(&math_api,&input,a,eyes));
    for(int i=0;i<2;++i) {
        double q[4],angles[3];
        assert(pose_read(&math_api,&eyes[i],q) && pose_angles(&math_api,q,angles));
        near_value(angles[0],a->yaw+yaw);
        near_value(angles[1],pitch);
        near_value(angles[2],roll);
    }
    double physical[]={yaw,pitch,roll},angles[2],offset[3];
    // A calibrated midpoint away from the head must return to the camera
    // even if the user looks down while pressing the left stick.
    input.eyes[0].position[0]=-.032f;
    input.eyes[1].position[0]= .032f;
    input.eyes[0].position[2]=input.eyes[1].position[2]=.04f;
    assert(camera_return_target(&math_api,&input,a,physical,a->yaw,0,1,angles,offset));
    near_value(angles[0],-yaw);
    near_value(angles[1],0);
    near_value(offset[0],-.04*sin(a->yaw-yaw));
    near_value(offset[1],0);
    near_value(offset[2],-.04*cos(a->yaw-yaw));
}
int main(void) {
    SourceAnchorState state={0};
    CameraFollowState mode={0};
    ManagedEyePose camera=pose(.3,9.61773*rad,.12);
    assert(source_anchor_capture(&state,&math_api,1,&camera,1));
    assert(state.anchor.pitch==0);
    for(int i=-3;i<=3;++i) {
        camera=pose(.4,9.61773*rad,.12);
        camera.position[0]=(float)i;
        assert(camera_follow_source(&mode,&state,&math_api,1,&camera,1,0));
        near_value(state.anchor.position[0],i);
        near_value(state.anchor.yaw,.4);
        assert(state.anchor.pitch==0);
        check_head(&state.anchor,i*15*rad,0,0);
        check_head(&state.anchor,i*15*rad,-.21,.12);
    }
    mode.disabled=1;
    camera=pose(-.6,-1.201*rad,0);
    assert(camera_follow_source(&mode,&state,&math_api,1,&camera,1,0));
    near_value(state.anchor.yaw,.4);
    assert(camera_follow_source(&mode,&state,&math_api,1,&camera,1,1));
    near_value(state.anchor.yaw,-.6);
    assert(state.anchor.pitch==0);
    source_anchor_retire(&state);
    camera=pose(.8,-1.201*rad,0);
    assert(source_anchor_capture(&state,&math_api,2,&camera,1));
    assert(camera_follow_source(&mode,&state,&math_api,2,&camera,1,0));
    near_value(state.anchor.yaw,.8);
    check_head(&state.anchor,.25,.32,0);
    camera.rotation[3]=NAN;
    assert(!camera_follow_source(&mode,&state,&math_api,2,&camera,1,1));
    near_value(state.anchor.yaw,.8);
    assert(state.anchor.pitch==0);
    puts("PASS: level camera, physical head motion, return, freeze and scene change");
    return 0;
}
