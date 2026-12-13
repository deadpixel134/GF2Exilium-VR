#ifndef GF2VR_RUNTIME_LOGGING_STATE_H
#define GF2VR_RUNTIME_LOGGING_STATE_H
/* Cold configuration read by the pinned bootstrap worker, then changed only by a
   confirmed live-settings transaction on the main thread. No polling, loader-lock I/O, or diagnostic-dependent production lifetime. */
#ifdef GF2VR_OPTIONAL_LOGGING
extern unsigned gf2vr_runtime_logging_enabled;
extern unsigned gf2vr_log_policy_ready;
#define GF2VR_LOGGING_ALLOWED() __atomic_load_n(&gf2vr_runtime_logging_enabled,__ATOMIC_ACQUIRE)
#else
#define GF2VR_LOGGING_ALLOWED() 1u
#endif
#endif
