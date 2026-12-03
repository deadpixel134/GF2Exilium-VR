using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json.Nodes;

namespace GF2VR.Installer;
internal static class PublicTransportChecks
{
    private sealed class Handler(Func<HttpRequestMessage,HttpResponseMessage> respond) : HttpMessageHandler
    {
        internal int Calls;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token)
        {
            token.ThrowIfCancellationRequested(); ++Calls;
            if(request.Headers.Authorization!=null || request.RequestUri!.Scheme!="https" || request.Method!=HttpMethod.Get)
                throw new InvalidDataException("Anonymous HTTPS GET required");
            return Task.FromResult(respond(request));
        }
    }
    // Delivers one byte per read; a null delay never delivers again.
    private sealed class Slow(byte[] data,int gap,int? stopAt=null) : Stream
    {
        private int position;
        public override async ValueTask<int> ReadAsync(Memory<byte> buffer,CancellationToken token=default)
        {
            if(position>=data.Length)return 0;
            await Task.Delay(position==stopAt?Timeout.Infinite:gap,token);
            buffer.Span[0]=data[position++];return 1;
        }
        public override int Read(byte[] buffer,int offset,int count)=>throw new NotSupportedException();
        public override bool CanRead=>true;public override bool CanSeek=>false;public override bool CanWrite=>false;
        public override long Length=>throw new NotSupportedException();
        public override long Position{get=>throw new NotSupportedException();set=>throw new NotSupportedException();}
        public override void Flush(){}
        public override long Seek(long offset,SeekOrigin origin)=>throw new NotSupportedException();
        public override void SetLength(long value)=>throw new NotSupportedException();
        public override void Write(byte[] buffer,int offset,int count)=>throw new NotSupportedException();
    }
    private sealed class Percent(Action<int> action) : IProgress<int> { public void Report(int value)=>action(value); }
    internal static async Task<int> Run()
    {
        int checks=0;void Check(bool ok,string why){++checks;if(!ok)throw new InvalidDataException(why);}
        async Task Reject(Func<Task> action,string why){++checks;try{await action();}catch(Exception e)when(e is InstallError or HttpRequestException or OperationCanceledException){return;}throw new InvalidDataException("Expected rejection "+why);}
        byte[] data=Encoding.UTF8.GetBytes("verified descriptor");
        var asset=new ReleaseAsset(123,"GF2VR-Clean-update.json",data.Length,Paths.Hash(data));
        string api="https://api.github.com/"+UpdatePolicy.Api+"releases/assets/123";
        string download="https://github.com/"+UpdatePolicy.Repository+"/releases/download/v1.1.7/"+asset.Name;
        string mode="normal";
        HttpResponseMessage Response(HttpRequestMessage request)
        {
            string url=request.RequestUri!.AbsoluteUri;
            if(mode=="http-error")return new(HttpStatusCode.Forbidden);
            if(url==UpdatePolicy.CatalogUrl)return new(HttpStatusCode.OK){Content=new StringContent(mode=="catalog-grown"?new string(' ',1024*1024)+"[]":mode=="catalog-huge"?new string(' ',UpdatePolicy.MaxCatalog)+"[]":"[]")};
            if(url==api){var json=new JsonObject{["id"]=123,["name"]=asset.Name,["size"]=asset.Bytes,["state"]="uploaded",["url"]=api,["digest"]="sha256:"+(mode=="digest"?new string('0',64):asset.Hash),["browser_download_url"]=mode=="foreign-url"?"https://example.invalid/file":download};return new(HttpStatusCode.OK){Content=new StringContent(json.ToJsonString())};}
            if(url==download){var response=new HttpResponseMessage(HttpStatusCode.Found);response.Headers.Location=new Uri(mode=="foreign-redirect"?"https://example.invalid/secret":"https://release-assets.githubusercontent.com/fixture");return response;}
            if(url=="https://release-assets.githubusercontent.com/fixture")return new(HttpStatusCode.OK){Content=mode is "slow" or "stalled"?new StreamContent(new Slow(data,100,mode=="stalled"?3:null)):new ByteArrayContent(mode=="payload"?Encoding.UTF8.GetBytes("wrong"):mode=="large"?new byte[4096]:data)};
            throw new InvalidDataException("Unexpected URL "+url);
        }
        var handler=new Handler(Response);using var http=new HttpClient(handler);var client=new GithubOwnerClient(http);
        Check(client.Available,"no CLI/account prerequisite");
        Check(Encoding.UTF8.GetString(await client.Releases(default))=="[]","public catalog");
        Check((await client.Metadata(asset,default)).SequenceEqual(data),"metadata redirect and SHA256");
        mode="catalog-grown";Check((await client.Releases(default)).Length==1024*1024+2,"grown list accepted");
        mode="catalog-huge";await Reject(async()=>{await client.Releases(default);},"unbounded list");mode="normal";
        Check(handler.Calls==6,"only pinned API/download/storage routes");
        foreach(string invalid in new[]{"digest","foreign-url","foreign-redirect","payload","large","http-error"}){
            mode=invalid;await Reject(async()=>{await client.Metadata(asset,default);},invalid);
        }
        string slowFolder=Path.Combine(AppContext.BaseDirectory,"slow-download-fixture");Directory.CreateDirectory(slowFolder);
        var reports=new List<int>();var stall=TimeSpan.FromMilliseconds(900);var watch=System.Diagnostics.Stopwatch.StartNew();
        mode="slow";await client.Download(asset,Path.Combine(slowFolder,"slow.bin"),default,new Percent(reports.Add),stall);
        Check(watch.Elapsed>stall&&File.ReadAllBytes(Path.Combine(slowFolder,"slow.bin")).SequenceEqual(data),"slow but moving download outlasts the stall limit");
        Check(reports.Count>2&&reports[^1]==100&&reports.SequenceEqual(reports.Distinct().Order()),"download progress");
        mode="stalled";Exception? stopped=null;try{await client.Download(asset,Path.Combine(slowFolder,"stalled.bin"),default,null,stall);}catch(OperationCanceledException e){stopped=e;}
        Check(stopped!=null&&UpdateService.Refusal(stopped).Key=="updateAccess","stalled download is reported as a connection failure");
        Check(UpdateService.Refusal(new HttpRequestException()).Key=="updateAccess"&&UpdateService.Refusal(new IOException()).Key=="fileError"&&UpdateService.Refusal(new InvalidDataException()).Key=="updateInvalid"&&
            UpdateService.Refusal(new InstallError("modified")).Key=="modified","connection, disk and integrity failures stay distinct");
        mode="normal";using var canceled=new CancellationTokenSource();canceled.Cancel();await Reject(async()=>{await client.Releases(canceled.Token);},"cancellation");
        File.WriteAllBytes(Path.Combine(AppContext.BaseDirectory,"public-transport-validation.json"),Contract.Encode(new{passed=true,checks,anonymousHttps=true,noCliRequired=true,realNetworkRequests=0}));return 0;
    }
    internal static async Task<int> CheckPublic()
    {
        var client=new GithubOwnerClient();var catalog=await client.Releases(default);
        var release=UpdatePolicy.Select(catalog,"1.1.4","Dirty")??throw new InstallError("updateInvalid");
        if(UpdatePolicy.DiscoverVersion(catalog,"1.1.4")!=release.Version||string.IsNullOrWhiteSpace(UpdatePolicy.ReleaseBody(catalog,release.Version)))throw new InstallError("updateInvalid");
        if(catalog.Length>UpdatePolicy.MaxCatalog/2)throw new InvalidDataException("Public release list is approaching its limit");
        var bytes=await client.Metadata(release.Descriptor,default);var descriptor=UpdatePolicy.Descriptor(bytes,release);
        File.WriteAllBytes(Path.Combine(AppContext.BaseDirectory,"public-source-validation.json"),Contract.Encode(new{passed=true,anonymousHttps=true,noCliOrLogin=true,repository=UpdatePolicy.Repository,catalogBytes=catalog.Length,release.Version,release.Id,descriptorHash=Paths.Hash(bytes),descriptor.BuildFlavor,credentialsRead=false,installationWrites=0}));return 0;
    }
}
