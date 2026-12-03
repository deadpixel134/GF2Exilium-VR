/* Logging first enabled while running: cold start OFF, then ON, OFF, ON.
   Uses the real queue, worker and file. No game is launched. */
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#define GF2VR_OPTIONAL_LOGGING 1
#define GF2VR_PORTABLE_BINDING 1
#define GF2VR_TOUCH_PRIVATE 1
#include "../common/src/bootstrap/callback_observer.c"
void gf2vr_version_set_self(HINSTANCE unused){(void)unused;}
static void check(int ok,const char *what){if(!ok){fprintf(stderr,"FAIL %s\n",what);exit(1);}}
static char text[1<<20];
static int has(const char *path,const char *word){
 FILE *f=fopen(path,"rb");if(!f)return 0;size_t n=fread(text,1,sizeof(text)-1,f);fclose(f);text[n]=0;return strstr(text,word)!=0;
}
static long size(const char *path){FILE *f=fopen(path,"rb");if(!f)return -1;fseek(f,0,SEEK_END);long n=ftell(f);fclose(f);return n;}
static void enable(unsigned on){
 /* Same order as live_settings_install_values. */
 __atomic_store_n(&gf2vr_runtime_logging_enabled,on,__ATOMIC_RELEASE);
 if(on)event_log_initialize();
}
int main(int argc,char **argv){
 check(argc==2,"log path argument");check(size(argv[1])<0,"fresh output required");
 mbstowcs((wchar_t *)gf2vr_paths.log,argv[1],1024);gf2vr_paths.ready=1;
 event_log_initialize();event("cold_off",1,1);Sleep(600);check(size(argv[1])<0,"cold OFF writes nothing");
 SetLastError(77);enable(1);check(GetLastError()==77,"last error preserved");
 event("late_on",2,1);Sleep(800);check(has(argv[1],"late_on"),"live ON writes the main log");
 check(!has(argv[1],"cold_off"),"OFF record not kept");
 EventLogStorage *storage=event_logger.storage;enable(1);check(event_logger.storage==storage,"repeated ON keeps one queue");
 enable(0);event("off_again",3,1);Sleep(800);long quiet=size(argv[1]);Sleep(11500);
 check(!has(argv[1],"off_again")&&size(argv[1])==quiet,"OFF stops records and the ten-second summary");
 enable(1);event("on_again",4,1);Sleep(800);check(has(argv[1],"on_again"),"second ON writes again");
 puts("PASS late logging");return 0;
}
