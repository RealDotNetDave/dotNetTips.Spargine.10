## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark.ReadAllTextSafeAsync()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       xor       eax,eax
       mov       [rbp-28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-20],ymm4
       mov       [rbp+10],rcx
       call      qword ptr [7FFA3E067570]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Create()
       mov       [rbp-18],rax
       mov       rax,[rbp+10]
       mov       [rbp-28],rax
       mov       dword ptr [rbp-20],0FFFFFFFF
       lea       rdx,[rbp-28]
       lea       rcx,[rbp-18]
       call      qword ptr [7FFA3E067558]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start[[DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark+<ReadAllTextSafeAsync>d__10, DotNetTips.Spargine.Extensions.BenchmarkTests]](<ReadAllTextSafeAsync>d__10 ByRef)
       lea       rcx,[rbp-18]
       call      qword ptr [7FFA3E067588]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.get_Task()
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 85
```
```assembly
; BenchmarkDotNet.Helpers.AwaitHelper.GetResult(System.Threading.Tasks.Task)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rcx,[rbp+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3DFEFBD0]; System.Threading.Tasks.Task.GetAwaiter()
       mov       [rbp-8],rax
       lea       rcx,[rbp-8]
       call      qword ptr [7FFA3DFEFBE8]; System.Runtime.CompilerServices.TaskAwaiter.GetResult()
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 53
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Create()
       xor       eax,eax
       ret
; Total bytes of code 3
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start[[DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark+<ReadAllTextSafeAsync>d__10, DotNetTips.Spargine.Extensions.BenchmarkTests]](<ReadAllTextSafeAsync>d__10 ByRef)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rcx,[rbp+18]
       call      qword ptr [7FFA3E0675A0]; System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[[DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark+<ReadAllTextSafeAsync>d__10, DotNetTips.Spargine.Extensions.BenchmarkTests]](<ReadAllTextSafeAsync>d__10 ByRef)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 35
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.get_Task()
       mov       rax,[rcx]
       test      rax,rax
       je        short M04_L00
       ret
M04_L00:
       lea       rax,[System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Threading.Tasks.VoidTaskResult, System.Private.CoreLib]].GetStateMachineBox[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef, System.Threading.Tasks.Task`1<System.Threading.Tasks.VoidTaskResult> ByRef)]
       jmp       qword ptr [rax]
; Total bytes of code 19
```
```assembly
; System.Threading.Tasks.Task.GetAwaiter()
       mov       rax,rcx
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.TaskAwaiter.GetResult()
       mov       rcx,[rcx]
       mov       eax,[rcx+34]
       and       eax,11000000
       cmp       eax,1000000
       jne       short M06_L00
       ret
M06_L00:
       lea       rax,[System.Runtime.CompilerServices.AsyncTaskMethodBuilder`1[[System.Threading.Tasks.VoidTaskResult, System.Private.CoreLib]].GetStateMachineBox[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef, System.Threading.Tasks.Task`1<System.Threading.Tasks.VoidTaskResult> ByRef)]
       xor       edx,edx
       jmp       qword ptr [rax]
; Total bytes of code 31
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark.CreateTempFileThenMove()
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rcx,[rax+1B0]
       mov       rdx,2756B311620
       xor       r8d,r8d
       call      qword ptr [7FFA3E067480]; DotNetTips.Spargine.Extensions.FileInfoExtensions.WriteAllTextAtomic(System.IO.FileInfo, System.String, System.Text.Encoding)
       mov       rax,[rbp+10]
       mov       rcx,[rax+1B0]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E067498]; System.IO.FileInfo.get_Length()
       mov       [rbp-8],rax
       mov       rdx,[rbp-8]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E067468]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Int64, System.Private.CoreLib]](Int64)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 88
```
```assembly
; DotNetTips.Spargine.Extensions.FileInfoExtensions.WriteAllTextAtomic(System.IO.FileInfo, System.String, System.Text.Encoding)
; 		file = file.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		content = content.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		encoding ??= Encoding.UTF8;
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var directory = file.Directory ?? throw new InvalidOperationException();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var tempPath = Path.Combine(directory.FullName, $".{file.Name}.{Guid.NewGuid():N}.tmp");
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		File.WriteAllText(tempPath, content, encoding);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (file.Exists)
; 			^^^^^^^^^^^^^^^^
; 				File.Replace(tempPath, file.FullName, destinationBackupFileName: null, ignoreMetadataErrors: true);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				File.Move(tempPath, file.FullName);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			file.Refresh();
; 			^^^^^^^^^^^^^^^
; 			if (File.Exists(tempPath))
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				File.Delete(tempPath);
; 				^^^^^^^^^^^^^^^^^^^^^^
; 		}
; 		^
       push      rbp
       sub       rsp,0E0
       lea       rbp,[rsp+0E0]
       xor       eax,eax
       mov       [rbp-0B8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0B0],ymm4
       vmovdqu   ymmword ptr [rbp-90],ymm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       vmovdqa   xmmword ptr [rbp-10],xmm4
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       rax,2756B311688
       mov       [rsp+20],rax
       mov       rdx,[rbp+10]
       mov       rcx,7FFA3E0A0F18
       xor       r8d,r8d
       mov       r9,2756B300008
       call      qword ptr [7FFA3DDCE670]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+10],rax
       mov       rax,2756B3116A8
       mov       [rsp+20],rax
       mov       rdx,[rbp+18]
       mov       rcx,7FFA3DE30BA8
       xor       r8d,r8d
       mov       r9,2756B300008
       call      qword ptr [7FFA3DDCE670]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
       cmp       qword ptr [rbp+20],0
       jne       short M01_L00
       mov       rcx,7FFA3E164D08
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFA3DF6FAC8]; System.Text.Encoding.get_UTF8()
       mov       [rbp+20],rax
M01_L00:
       mov       rcx,[rbp+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E0674E0]; System.IO.FileInfo.get_Directory()
       mov       [rbp-38],rax
       mov       rax,[rbp-38]
       mov       [rbp-40],rax
       cmp       qword ptr [rbp-38],0
       jne       short M01_L01
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-60],rax
       mov       rcx,[rbp-60]
       call      qword ptr [7FFA3E0674F8]
       mov       rcx,[rbp-60]
       call      CORINFO_HELP_THROW
       int       3
M01_L01:
       mov       rcx,[rbp-40]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3DDCE880]; System.IO.DirectoryInfo.Create()
       mov       rax,[rbp-40]
       mov       [rbp-68],rax
       mov       rcx,[rbp-68]
       mov       rdx,7FFA3E164D10
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rcx,[rbp-68]
       mov       rax,[rbp-68]
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       mov       [rbp-48],rax
       lea       rcx,[rbp-30]
       mov       edx,6
       mov       r8d,2
       call      qword ptr [7FFA3DC54E70]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler..ctor(Int32, Int32)
       lea       rcx,[rbp-30]
       mov       rdx,2756B300658
       call      qword ptr [7FFA3DC54E88]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       mov       rax,[rbp+10]
       mov       [rbp-70],rax
       mov       rcx,[rbp-70]
       mov       rdx,7FFA3E164E18
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rcx,[rbp-70]
       mov       rax,[rbp-70]
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+38]
       mov       [rbp-90],rax
       mov       rdx,[rbp-90]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFA3DC5E4C0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       lea       rcx,[rbp-30]
       mov       rdx,2756B300658
       call      qword ptr [7FFA3DC54E88]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       lea       rcx,[rbp-58]
       call      qword ptr [7FFA3DDCE820]; System.Guid.NewGuid()
       vmovups   xmm0,[rbp-58]
       vmovups   [rbp-0A0],xmm0
       lea       rdx,[rbp-0A0]
       lea       rcx,[rbp-30]
       mov       r8,2756B30B300
       call      qword ptr [7FFA3E0674C8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Guid, System.Private.CoreLib]](System.Guid, System.String)
       lea       rcx,[rbp-30]
       mov       rdx,2756B3116D0
       call      qword ptr [7FFA3DC54E88]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       lea       rcx,[rbp-30]
       call      qword ptr [7FFA3DC54EA0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.ToStringAndClear()
       mov       [rbp-0A8],rax
       mov       rdx,[rbp-0A8]
       mov       rcx,[rbp-48]
       call      qword ptr [7FFA3DDCE898]; System.IO.Path.Combine(System.String, System.String)
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       mov       rdx,[rbp+18]
       mov       r8,[rbp+20]
       call      qword ptr [7FFA3E067528]; System.IO.File.WriteAllText(System.String, System.String, System.Text.Encoding)
       nop
       mov       rax,[rbp+10]
       mov       [rbp-78],rax
       mov       rcx,[rbp-78]
       mov       rdx,7FFA3E164F20
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rcx,[rbp-78]
       mov       rax,[rbp-78]
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax]
       test      eax,eax
       je        short M01_L02
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFA3E165028
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rcx,[rbp-80]
       mov       rax,[rbp-80]
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       mov       [rbp-0B0],rax
       mov       rdx,[rbp-0B0]
       mov       rcx,[rbp-8]
       xor       r8d,r8d
       mov       r9d,1
       call      qword ptr [7FFA3E067540]
       jmp       short M01_L03
M01_L02:
       mov       rcx,7FFA3E165130
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFA3E165138
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rcx,[rbp-88]
       mov       rax,[rbp-88]
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       mov       [rbp-0B8],rax
       mov       rdx,[rbp-0B8]
       mov       rcx,[rbp-8]
       call      qword ptr [7FFA3E067558]; System.IO.File.Move(System.String, System.String)
M01_L03:
       mov       rcx,[rbp+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E067570]; System.IO.FileSystemInfo.Refresh()
       nop
       call      M01_L04
       nop
       mov       rcx,7FFA3E165248
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,0E0
       pop       rbp
       ret
M01_L04:
       sub       rsp,28
       mov       rcx,[rbp-8]
       call      qword ptr [7FFA3DC5F138]; System.IO.File.Exists(System.String)
       test      eax,eax
       je        short M01_L05
       mov       rcx,7FFA3E165240
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbp-8]
       call      qword ptr [7FFA3E067588]
M01_L05:
       mov       rcx,7FFA3E165244
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 933
```
```assembly
; System.IO.FileInfo.get_Length()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rcx,rbx
       call      qword ptr [7FFA945F71A0]; Precode of System.IO.FileSystemInfo.EnsureDataInitialized()
       test      byte ptr [rbx+30],10
       jne       short M02_L00
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [rax]
M02_L00:
       call      qword ptr [7FFA945E4650]
       mov       rsi,rax
       call      qword ptr [7FFA945EEB40]
       mov       rcx,rax
       mov       rdx,[rbx+8]
       call      qword ptr [7FFA945ED9D8]
       mov       rdx,rax
       mov       r8,[rbx+8]
       mov       rcx,rsi
       call      qword ptr [7FFA945F6978]
       mov       rcx,rsi
       call      qword ptr [7FFA945D8FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 97
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Int64, System.Private.CoreLib]](Int64)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E067900]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       lea       rdx,[rbp+18]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E0678D0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.Int64, System.Private.CoreLib]](Int64 ByRef)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 61
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark.WriteAllTextAtomic()
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rcx,[rax+1B0]
       mov       rdx,2126F831620
       xor       r8d,r8d
       call      qword ptr [7FFA3E087348]; DotNetTips.Spargine.Extensions.FileInfoExtensions.WriteAllTextAtomic(System.IO.FileInfo, System.String, System.Text.Encoding)
       mov       rax,[rbp+10]
       mov       rcx,[rax+1B0]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E087360]; System.IO.FileInfo.get_Length()
       mov       [rbp-8],rax
       mov       rdx,[rbp-8]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E087330]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Int64, System.Private.CoreLib]](Int64)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 88
```
```assembly
; DotNetTips.Spargine.Extensions.FileInfoExtensions.WriteAllTextAtomic(System.IO.FileInfo, System.String, System.Text.Encoding)
; 		file = file.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		content = content.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		encoding ??= Encoding.UTF8;
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var directory = file.Directory ?? throw new InvalidOperationException();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var tempPath = Path.Combine(directory.FullName, $".{file.Name}.{Guid.NewGuid():N}.tmp");
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		File.WriteAllText(tempPath, content, encoding);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (file.Exists)
; 			^^^^^^^^^^^^^^^^
; 				File.Replace(tempPath, file.FullName, destinationBackupFileName: null, ignoreMetadataErrors: true);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				File.Move(tempPath, file.FullName);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			file.Refresh();
; 			^^^^^^^^^^^^^^^
; 			if (File.Exists(tempPath))
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				File.Delete(tempPath);
; 				^^^^^^^^^^^^^^^^^^^^^^
; 		}
; 		^
       push      rbp
       sub       rsp,0E0
       lea       rbp,[rsp+0E0]
       xor       eax,eax
       mov       [rbp-0B8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0B0],ymm4
       vmovdqu   ymmword ptr [rbp-90],ymm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       vmovdqa   xmmword ptr [rbp-10],xmm4
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       rax,2126F831688
       mov       [rsp+20],rax
       mov       rdx,[rbp+10]
       mov       rcx,7FFA3E0C0888
       xor       r8d,r8d
       mov       r9,2126F820008
       call      qword ptr [7FFA3DDEE670]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+10],rax
       mov       rax,2126F8316A8
       mov       [rsp+20],rax
       mov       rdx,[rbp+18]
       mov       rcx,7FFA3DE50BA8
       xor       r8d,r8d
       mov       r9,2126F820008
       call      qword ptr [7FFA3DDEE670]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
       cmp       qword ptr [rbp+20],0
       jne       short M01_L00
       mov       rcx,7FFA3E184D08
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFA3DF8FAC8]; System.Text.Encoding.get_UTF8()
       mov       [rbp+20],rax
M01_L00:
       mov       rcx,[rbp+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E0873A8]; System.IO.FileInfo.get_Directory()
       mov       [rbp-38],rax
       mov       rax,[rbp-38]
       mov       [rbp-40],rax
       cmp       qword ptr [rbp-38],0
       jne       short M01_L01
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-60],rax
       mov       rcx,[rbp-60]
       call      qword ptr [7FFA3E0873C0]
       mov       rcx,[rbp-60]
       call      CORINFO_HELP_THROW
       int       3
M01_L01:
       mov       rcx,[rbp-40]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3DDEE880]; System.IO.DirectoryInfo.Create()
       mov       rax,[rbp-40]
       mov       [rbp-68],rax
       mov       rcx,[rbp-68]
       mov       rdx,7FFA3E184D10
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rcx,[rbp-68]
       mov       rax,[rbp-68]
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       mov       [rbp-48],rax
       lea       rcx,[rbp-30]
       mov       edx,6
       mov       r8d,2
       call      qword ptr [7FFA3DC74E70]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler..ctor(Int32, Int32)
       lea       rcx,[rbp-30]
       mov       rdx,2126F820658
       call      qword ptr [7FFA3DC74E88]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       mov       rax,[rbp+10]
       mov       [rbp-70],rax
       mov       rcx,[rbp-70]
       mov       rdx,7FFA3E184E18
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rcx,[rbp-70]
       mov       rax,[rbp-70]
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+38]
       mov       [rbp-90],rax
       mov       rdx,[rbp-90]
       lea       rcx,[rbp-30]
       call      qword ptr [7FFA3DC7E4C0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       lea       rcx,[rbp-30]
       mov       rdx,2126F820658
       call      qword ptr [7FFA3DC74E88]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       lea       rcx,[rbp-58]
       call      qword ptr [7FFA3DDEE820]; System.Guid.NewGuid()
       vmovups   xmm0,[rbp-58]
       vmovups   [rbp-0A0],xmm0
       lea       rdx,[rbp-0A0]
       lea       rcx,[rbp-30]
       mov       r8,2126F82B300
       call      qword ptr [7FFA3E087390]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Guid, System.Private.CoreLib]](System.Guid, System.String)
       lea       rcx,[rbp-30]
       mov       rdx,2126F8316D0
       call      qword ptr [7FFA3DC74E88]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       lea       rcx,[rbp-30]
       call      qword ptr [7FFA3DC74EA0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.ToStringAndClear()
       mov       [rbp-0A8],rax
       mov       rdx,[rbp-0A8]
       mov       rcx,[rbp-48]
       call      qword ptr [7FFA3DDEE898]; System.IO.Path.Combine(System.String, System.String)
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       mov       rdx,[rbp+18]
       mov       r8,[rbp+20]
       call      qword ptr [7FFA3E0873F0]; System.IO.File.WriteAllText(System.String, System.String, System.Text.Encoding)
       nop
       mov       rax,[rbp+10]
       mov       [rbp-78],rax
       mov       rcx,[rbp-78]
       mov       rdx,7FFA3E184F20
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rcx,[rbp-78]
       mov       rax,[rbp-78]
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax]
       test      eax,eax
       je        short M01_L02
       mov       rax,[rbp+10]
       mov       [rbp-80],rax
       mov       rcx,[rbp-80]
       mov       rdx,7FFA3E185028
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rcx,[rbp-80]
       mov       rax,[rbp-80]
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       mov       [rbp-0B0],rax
       mov       rdx,[rbp-0B0]
       mov       rcx,[rbp-8]
       xor       r8d,r8d
       mov       r9d,1
       call      qword ptr [7FFA3E087408]
       jmp       short M01_L03
M01_L02:
       mov       rcx,7FFA3E185130
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+10]
       mov       [rbp-88],rax
       mov       rcx,[rbp-88]
       mov       rdx,7FFA3E185138
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rcx,[rbp-88]
       mov       rax,[rbp-88]
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       mov       [rbp-0B8],rax
       mov       rdx,[rbp-0B8]
       mov       rcx,[rbp-8]
       call      qword ptr [7FFA3E087420]; System.IO.File.Move(System.String, System.String)
M01_L03:
       mov       rcx,[rbp+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E087438]; System.IO.FileSystemInfo.Refresh()
       nop
       call      M01_L04
       nop
       mov       rcx,7FFA3E185248
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,0E0
       pop       rbp
       ret
M01_L04:
       sub       rsp,28
       mov       rcx,[rbp-8]
       call      qword ptr [7FFA3DC7F138]; System.IO.File.Exists(System.String)
       test      eax,eax
       je        short M01_L05
       mov       rcx,7FFA3E185240
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbp-8]
       call      qword ptr [7FFA3E087450]
M01_L05:
       mov       rcx,7FFA3E185244
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
; Total bytes of code 933
```
```assembly
; System.IO.FileInfo.get_Length()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rcx,rbx
       call      qword ptr [7FFA945F71A0]; Precode of System.IO.FileSystemInfo.EnsureDataInitialized()
       test      byte ptr [rbx+30],10
       jne       short M02_L00
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [rax]
M02_L00:
       call      qword ptr [7FFA945E4650]
       mov       rsi,rax
       call      qword ptr [7FFA945EEB40]
       mov       rcx,rax
       mov       rdx,[rbx+8]
       call      qword ptr [7FFA945ED9D8]
       mov       rdx,rax
       mov       r8,[rbx+8]
       mov       rcx,rsi
       call      qword ptr [7FFA945F6978]
       mov       rcx,rsi
       call      qword ptr [7FFA945D8FC0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 97
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Int64, System.Private.CoreLib]](Int64)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rcx,[rbp+10]
       call      qword ptr [7FFA3E0877C8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       lea       rdx,[rbp+18]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3E087798]; BenchmarkDotNet.Engines.Consumer.Consume[[System.Int64, System.Private.CoreLib]](Int64 ByRef)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 61
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark.WriteAllTextAtomicAsync()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       xor       eax,eax
       mov       [rbp-28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-20],ymm4
       mov       [rbp+10],rcx
       call      qword ptr [7FFA3E077360]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Create()
       mov       [rbp-18],rax
       mov       rax,[rbp+10]
       mov       [rbp-28],rax
       mov       dword ptr [rbp-20],0FFFFFFFF
       lea       rdx,[rbp-28]
       lea       rcx,[rbp-18]
       call      qword ptr [7FFA3E077348]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start[[DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark+<WriteAllTextAtomicAsync>d__19, DotNetTips.Spargine.Extensions.BenchmarkTests]](<WriteAllTextAtomicAsync>d__19 ByRef)
       lea       rcx,[rbp-18]
       call      qword ptr [7FFA3E077378]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.get_Task()
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 85
```
```assembly
; BenchmarkDotNet.Helpers.AwaitHelper.GetResult(System.Threading.Tasks.Task)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rcx,[rbp+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFA3DFFFBA0]; System.Threading.Tasks.Task.GetAwaiter()
       mov       [rbp-8],rax
       lea       rcx,[rbp-8]
       call      qword ptr [7FFA3DFFFBB8]; System.Runtime.CompilerServices.TaskAwaiter.GetResult()
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 53
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Create()
       xor       eax,eax
       ret
; Total bytes of code 3
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start[[DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark+<WriteAllTextAtomicAsync>d__19, DotNetTips.Spargine.Extensions.BenchmarkTests]](<WriteAllTextAtomicAsync>d__19 ByRef)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rcx,[rbp+18]
       call      qword ptr [7FFA3E077390]; System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[[DotNetTips.Spargine.Extensions.BenchmarkTests.FileInfoExtensionsBenchmark+<WriteAllTextAtomicAsync>d__19, DotNetTips.Spargine.Extensions.BenchmarkTests]](<WriteAllTextAtomicAsync>d__19 ByRef)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 35
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.get_Task()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,[rbx]
       test      rsi,rsi
       je        short M04_L00
       mov       rcx,7FFA3E2348F0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       mov       rcx,7FFA3E2348F4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFA3E2348F0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFA3E10EDD8]
; Total bytes of code 87
```
```assembly
; System.Threading.Tasks.Task.GetAwaiter()
       mov       rax,rcx
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.TaskAwaiter.GetResult()
       mov       rcx,[rcx]
       mov       eax,[rcx+34]
       and       eax,11000000
       cmp       eax,1000000
       jne       short M06_L00
       ret
M06_L00:
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       xor       edx,edx
       jmp       qword ptr [rax]
; Total bytes of code 31
```

