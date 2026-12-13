#ifndef GF2VR_LOG_POLICY_V2_H
#define GF2VR_LOG_POLICY_V2_H
/* Bootstrap worker only. No CRT or recursion. Never follow links or remove directories. */
typedef unsigned short LogW;
typedef struct { DWORD attributes, fields[10]; LogW name[260], alt[14]; } LogFind;
_Static_assert(sizeof(LogFind)==592,"WIN32_FIND_DATAW");
__declspec(dllimport) DWORD WINAPI GetFileAttributesW(const LogW *);
__declspec(dllimport) HANDLE WINAPI FindFirstFileW(const LogW *,LogFind *);
__declspec(dllimport) BOOL WINAPI FindNextFileW(HANDLE,LogFind *);
__declspec(dllimport) BOOL WINAPI FindClose(HANDLE);
__declspec(dllimport) BOOL WINAPI DeleteFileW(const LogW *);
__declspec(dllimport) BOOL WINAPI MoveFileExW(const LogW *,const LogW *,DWORD);
__declspec(dllimport) BOOL WINAPI FlushFileBuffers(HANDLE);
static int log_consume(const LogW **start,const LogW *token) {
    const LogW *s=*start;
    while(*token) if(*s++!=*token++)return 0;
    *start=s;return 1;
}
static int log_owned(const LogW *name) {
    if(!log_consume(&name,L"BOOTSTRAP-FLEX-001")){
        if(!log_consume(&name,L"GF2VR-CLEAN-")&&!log_consume(&name,L"GF2VR-DIRTY-"))return 0;
        unsigned n=0;
        while((*name>='0'&&*name<='9')||(*name>='A'&&*name<='Z')||*name=='-'){++name;++n;}
        if(!n||n>96)return 0;
    }
    log_consume(&name,L".inventory");
    return log_consume(&name,L".jsonl")&&!*name;
}
static int log_path_from_root(LogW *out,const LogW *suffix) {
    return gf2vr_path_join(out,gf2vr_paths.root,gf2vr_path_length(gf2vr_paths.root),suffix);
}
static int log_ordinary_directory(const LogW *p) {
    DWORD a=GetFileAttributesW(p);
    return a!=0xffffffffu && (a&0x410u)==0x10u;
}
static int log_clear_previous(void) {
    static LogW dir[GF2VR_PATH_CAPACITY],file[GF2VR_PATH_CAPACITY];
    if(!log_path_from_root(dir,L"vrmod\\logs"))return 0;
    if(!log_ordinary_directory(dir))return GetFileAttributesW(dir)==0xffffffffu&&GetLastError()==2;
    if(!log_path_from_root(dir,L"vrmod\\logs\\bootstrap"))return 0;
    if(!log_ordinary_directory(dir))return GetFileAttributesW(dir)==0xffffffffu&&GetLastError()==2;
    unsigned n=gf2vr_path_length(dir);
    if(!gf2vr_path_join(file,dir,n,L"*.jsonl"))return 0;
    LogFind data;
    HANDLE find=FindFirstFileW(file,&data);
    if(find==INVALID_HANDLE_VALUE)return GetLastError()==2;
    int ok=1;
    do {
        if(data.attributes&0x410u||!log_owned(data.name))continue;
        if(!gf2vr_path_join(file,dir,n,data.name)||!log_ordinary_directory(dir)||
           (GetFileAttributesW(file)&0x410u)||!DeleteFileW(file))ok=0;
    }while(FindNextFileW(find,&data));
    if(GetLastError()!=18)ok=0;
    FindClose(find);return ok;
}
static int log_replace(const LogW *path,const char *data,DWORD length) {
    static LogW temp[GF2VR_PATH_CAPACITY];
    unsigned n=gf2vr_path_length(path);
    if(n+16>=GF2VR_PATH_CAPACITY)return 0;
    for(unsigned i=0;i<n;i++)temp[i]=path[i];
    temp[n++]='.';DWORD pid=GetCurrentProcessId();
    do{temp[n++]=(LogW)('0'+pid%10);pid/=10;}while(pid);
    temp[n++]='.';temp[n++]='t';temp[n++]='m';temp[n++]='p';temp[n]=0;
    HANDLE f=CreateFileW(temp,0x40000000u,0,0,1,128,0);
    if(f==INVALID_HANDLE_VALUE)return 0;
    DWORD bytes=0;
    int ok=WriteFile(f,data,length,&bytes,0)&&bytes==length&&FlushFileBuffers(f);
    CloseHandle(f);
    if(ok&&MoveFileExW(temp,path,9))return 1;
    DeleteFileW(temp);return 0;
}
static int log_first_use(void) {
    static LogW marker[GF2VR_PATH_CAPACITY],folder[GF2VR_PATH_CAPACITY];
    const LogW *settings=GF2VR_CONTROLLER_FACE_CONFIG_PATH;
    if(!log_ordinary_directory(gf2vr_paths.root)||!log_path_from_root(folder,L"vrmod")||
       !log_ordinary_directory(folder)||!log_path_from_root(folder,L"vrmod\\config"))return 0;
    if(!log_ordinary_directory(folder)&&!CreateDirectoryW(folder,0))return 0;
    if(!log_path_from_root(marker,L"vrmod\\config\\logging-policy-v2.txt"))return 0;
    DWORD a=GetFileAttributesW(marker);
    if(a!=0xffffffffu){
        if(a&0x410u)return 0;
        HANDLE f=CreateFileW(marker,0x80000000u,1,0,3,128,0);
        if(f==INVALID_HANDLE_VALUE)return 0;
        char value[9];DWORD size=0;int ok=ReadFile(f,value,9,&size,0)&&size==8;CloseHandle(f);
        for(unsigned i=0;ok&&i<8;i++)if(value[i]!="complete"[i])ok=0;
        return ok;
    }
    if(GetLastError()!=2)return 0;
    /* All v1 decisions were terminal, including opt-in and fresh install.
       Never discard logs on an ambiguous or unreadable previous decision. */
    if(!log_path_from_root(folder,L"vrmod\\installer\\migrations\\runtime-logs-115.json"))return 0;
    DWORD history=GetFileAttributesW(folder);
    if(history!=0xffffffffu){
        if(history&0x410u)return 0;
        return log_replace(marker,"complete",8);
    }
    DWORD error=GetLastError();
    if(error!=2 && error!=3)return 0;
    a=GetFileAttributesW(settings);
    if(a!=0xffffffffu){
        if(a&0x410u)return 0;
        HANDLE f=CreateFileW(settings,0x80000000u,1,0,3,128,0);
        if(f==INVALID_HANDLE_VALUE)return 0;
        static char text[4097];DWORD n=0;int ok=ReadFile(f,text,sizeof(text),&n,0);CloseHandle(f);
        unsigned enabled=0;const char *token=0;
        if(!ok||!runtime_logging_config_locate(text,n,&enabled,&token))return 0;
        if(enabled){
            if(!token||n>=4096)return 0;
            unsigned pos=(unsigned)(token-text);
            for(unsigned i=n;i>pos+4;--i)text[i]=text[i-1];
            for(unsigned i=0;i<5;++i)text[pos+i]="false"[i];
            if(!log_replace(settings,text,n+1))return 0;
        }
    }else if(GetLastError()!=2)return 0;
    return log_clear_previous()&&log_replace(marker,"complete",8);
}
#endif
