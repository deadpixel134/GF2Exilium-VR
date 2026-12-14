#include <assert.h>
#include "common/src/stereo/live_settings_gesture.h"

int main(void) {
    LiveSettingsGesture state = {0};
    #define STEP(down, time) live_settings_gesture_step(&state, 1, down, time)
    assert(STEP(0, 0) == LSG_NONE);
    assert(STEP(1, 1) == LSG_NONE);
    assert(STEP(0, 800) == LSG_SHORT);
    assert(STEP(1, 900) == LSG_NONE);
    assert(STEP(1, 1699) == LSG_NONE);
    assert(STEP(1, 1700) == LSG_LONG);
    assert(STEP(1, 1800) == LSG_NONE);
    assert(STEP(0, 1810) == LSG_NONE);
    assert(STEP(1, 2000) == LSG_NONE);
    assert(STEP(0, 2800) == LSG_LONG);
    assert(STEP(1, 3000) == LSG_NONE);
    assert(live_settings_gesture_step(&state, 0, 0, 3900) == LSG_NONE);
    assert(STEP(1, 4000) == LSG_NONE);
    assert(STEP(0, 4050) == LSG_NONE);
    LiveSettingsInputGate gate = {0};
    assert(!live_settings_input_allowed(&gate, 1, 1, 1));
    assert(!live_settings_input_allowed(&gate, 0, 1, 0));
    assert(!live_settings_input_allowed(&gate, 0, 1, 1));
    assert(live_settings_input_allowed(&gate, 0, 1, 1));
    return 0;
}
